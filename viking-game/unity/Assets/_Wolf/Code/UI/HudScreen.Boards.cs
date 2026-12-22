using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Wolf.Core;
using Wolf.World;

namespace Wolf.UI
{
    /// <summary>The screens a beat's own play brings up: the steading's map, the tafl board and the channel through the ice.
    /// Their rules and input live with the play (WinterRoads, Cyneburh); this only draws them, and hands over the mouse.</summary>
    public sealed partial class HudScreen
    {
        const float Square = 64f; // a tafl square, Hud.uss

        VisualElement _tafl, _slides, _cursor, _men, _king, _turns, _channel, _roads, _sheet, _ink, _roadMarks, _roadRows, _you;
        Label _turnsText, _roadHint;
        readonly List<VisualElement> _slidePool = new(), _pegs = new(), _hunters = new(), _rows = new(), _badges = new(), _tiles = new();
        readonly int[] _hunterAt = new int[81];
        readonly bool[] _covered = new bool[81];
        readonly List<Vector2> _walk = new();
        Cyneburh _court;
        WinterRoads _shownRoads;
        bool _boardUp, _channelUp;
        int _boardKing, _boardCursor, _boardMoves, _mostTurns;
        (int row, bool comparing, Vector2? pin, bool pad) _roadsShown;
        float _roadsScale;

        void SetupBoards()
        {
            _tafl = _root.Q("tafl"); _slides = _root.Q("tafl-slides"); _cursor = _root.Q("tafl-cursor"); _men = _root.Q("tafl-men");
            _king = _root.Q("tafl-king"); _turns = _root.Q("tafl-turns"); _channel = _root.Q("channel");
            _roads = _root.Q("roads"); _sheet = _root.Q("roads-sheet"); _ink = _root.Q("roads-ink"); _roadMarks = _root.Q("roads-marks");
            _roadRows = _root.Q("roads-rows"); _roadHint = _root.Q<Label>("roads-hint");
            // the HUD may be switched off and on again over the same tree
            _slides.Clear(); _men.Clear(); _turns.Clear(); _slidePool.Clear(); _hunters.Clear(); _pegs.Clear(); _tiles.Clear();
            _boardUp = _channelUp = false;
            _shownRoads = null;
            _roadsScale = 0;

            _turnsText = new Label { pickingMode = PickingMode.Ignore };
            _turnsText.AddToClassList("hud-board__turns-text");
            _turns.Add(_turnsText);
            var ice = _root.Q("channel-ice");
            ice.Clear();
            for (int i = 0; i < Cyneburh.ChannelRows * Cyneburh.ChannelColumns; i++)
            {
                var tile = Part(ice, "hud-ice__tile");
                Part(tile, "hud-ice__cut");
                _tiles.Add(tile);
            }
            var squares = _root.Q("tafl-squares");
            squares.UnregisterCallback<PointerMoveEvent>(OverBoard);
            squares.UnregisterCallback<PointerDownEvent>(OnBoard);
            squares.RegisterCallback<PointerMoveEvent>(OverBoard);
            squares.RegisterCallback<PointerDownEvent>(OnBoard);
            _ink.generateVisualContent = DrawRoads;
            Glyphs.Legend(_root.Q("tafl-keys"), Actions, ("Gameplay/Move", "Choose a square"), ("Gameplay/Interact", "Slide the king"));
            Glyphs.Legend(_root.Q("channel-keys"), Actions, ("Gameplay/Move", "Left or right"), ("Gameplay/Interact", "Cut"));
            Glyphs.Legend(_root.Q("roads-keys"), Actions, ("Menu/MapUp", ""), ("Menu/MapDown", "Tasks"), ("Gameplay/Move", "Move the pin"),
                ("Menu/Submit", "Set"), ("Gameplay/Map", "Close"));
        }

        static VisualElement Part(VisualElement parent, string style)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(style);
            parent.Add(e);
            return e;
        }

        static Label Word(VisualElement parent, string text, string style)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            l.AddToClassList(style);
            parent.Add(l);
            return l;
        }

        static void Put(VisualElement e, Vector2 at) { e.style.left = at.x; e.style.top = at.y; }

        void UpdateBoards(GameModeService modes)
        {
            var play = Director != null && Director.Current ? Director.Current.Play : null;
            Tafl(play as Cyneburh, modes);
            Channel(play as Cyneburh);
            Roads(play as WinterRoads);
        }

        // ---- tafl ----

        static int Cell(Vector2 at) => Mathf.Clamp((int)(at.y / Square), 0, 8) * 9 + Mathf.Clamp((int)(at.x / Square), 0, 8);
        void OverBoard(PointerMoveEvent e) { if (_court) _court.PointAt(Cell(e.localPosition)); }
        void OnBoard(PointerDownEvent e) { if (_court && e.button == 0) _court.SlideTo(Cell(e.localPosition)); }

        void Tafl(Cyneburh court, GameModeService modes)
        {
            bool open = court && court.BoardOpen;
            if (open != _boardUp)
            {
                _boardUp = open;
                _court = open ? court : null;
                Show(_tafl, open);
                modes.ChoiceMenuOpen = open || DialogueScreen.Choosing; // the mouse is the player's hand on the board
                _boardKing = -1;
                Array.Fill(_hunterAt, -1);
                _tafl.EnableInClassList("hud-board--still", MenuKit.ReducedMotion);
            }
            if (!open) { if (!court) _mostTurns = 0; return; }
            if (court.BoardKing == _boardKing && court.BoardCursor == _boardCursor && court.BoardMoves == _boardMoves) return;
            if (_boardKing >= 0) MenuKit.Sound(court.BoardKing != _boardKing ? UiSound.Select : UiSound.Move);
            _boardKing = court.BoardKing; _boardCursor = court.BoardCursor; _boardMoves = court.BoardMoves;

            Move(_king, _boardKing % 9 * Square, _boardKing / 9 * Square);
            Move(_cursor, _boardCursor % 9 * Square, _boardCursor / 9 * Square);
            _cursor.EnableInClassList("hud-board__cursor--open", _boardCursor == _boardKing || court.CanSlide(_boardCursor));
            int used = 0;
            for (int i = 0; i < 81; i++)
                if (court.CanSlide(i)) Move(Spare(_slidePool, _slides, ref used, "hud-slide", i is 0 or 8 or 72 or 80 ? "hud-slide--home" : null), i % 9 * Square, i / 9 * Square);
            for (int i = used; i < _slidePool.Count; i++) Show(_slidePool[i], false);
            Hunters(court);

            _mostTurns = Mathf.Max(_mostTurns, _boardMoves);
            Set(_turnsText, _boardMoves == 1 ? "Last turn" : _boardMoves + " turns left");
            while (_pegs.Count < _mostTurns) _pegs.Add(Part(_turns, "hud-peg"));
            for (int i = 0; i < _pegs.Count; i++) { Show(_pegs[i], i < _mostTurns); _pegs[i].EnableInClassList("hud-peg--spent", i >= _boardMoves); }
        }

        /// <summary>Each hunter keeps its own piece, so the one that moved is seen to slide.</summary>
        void Hunters(Cyneburh court)
        {
            Array.Clear(_covered, 0, 81);
            for (int i = 0; i < _hunters.Count; i++)
                if (_hunterAt[i] >= 0 && court.Hunter(_hunterAt[i])) _covered[_hunterAt[i]] = true;
                else _hunterAt[i] = -1;
            int man = 0;
            for (int cell = 0; cell < 81; cell++)
            {
                if (!court.Hunter(cell) || _covered[cell]) continue;
                while (man < _hunters.Count && _hunterAt[man] >= 0) man++;
                if (man == _hunters.Count) _hunters.Add(Part(_men, "hud-piece"));
                _hunterAt[man] = cell;
                Move(_hunters[man], cell % 9 * Square, cell / 9 * Square);
            }
            for (int i = 0; i < _hunters.Count; i++) Show(_hunters[i], _hunterAt[i] >= 0);
        }

        // ---- the channel ----

        void Channel(Cyneburh fen)
        {
            bool open = fen && fen.ChannelOpen;
            if (open != _channelUp) Show(_channel, _channelUp = open);
            if (!open) return;
            for (int i = 0; i < _tiles.Count; i++)
            {
                int x = i % Cyneburh.ChannelColumns, y = i / Cyneburh.ChannelColumns; // the landing's row is the lowest
                var tile = _tiles[i];
                tile.EnableInClassList("hud-ice__tile--stone", fen.Shoal(x, y));
                tile.EnableInClassList("hud-ice__tile--water", fen.Opened(x, y));
                Show(tile[0], fen.Cutting(x, y));
            }
        }

        // ---- the map of the steading ----

        void Roads(WinterRoads roads)
        {
            var open = roads && roads.Browsing ? roads : null;
            if (open != _shownRoads)
            {
                _shownRoads = open;
                Show(_roads, open);
                if (open) LayRoads(open);
            }
            if (!open) return;
            var size = _root.layout.size;
            float fit = Mathf.Min(size.x / WinterRoads.SheetWide, size.y / WinterRoads.SheetHigh);
            if (fit > 0 && fit != _roadsScale) _sheet.style.scale = new Scale(Vector2.one * (_roadsScale = fit));
            var now = (open.LitRow, open.Comparing, open.PinCursor, Glyphs.UsingPad);
            if (now.Equals(_roadsShown)) return;
            _roadsShown = now;
            Glyphs.Write(_roadHint, open.MapHint, Actions, now.Item4);
            for (int i = 0; i < _rows.Count; i++) _rows[i].EnableInClassList("road-row--lit", i == now.LitRow);
            for (int i = 0; i < _badges.Count; i++) _badges[i].EnableInClassList("road-badge--lit", i == now.LitRow);
            open.Route(_walk);
            Show(_you, true);
            Show(_goalStud, _walk.Count > 1 && !now.PinCursor.HasValue);
            if (_walk.Count > 1) Put(_goalStud, _walk[^1]);
            _ink.MarkDirtyRepaint();
        }
        VisualElement _goalStud;

        /// <summary>Everything that stays as it is while the map is open: time stands still.</summary>
        void LayRoads(WinterRoads roads)
        {
            _roadsShown = (-9, false, null, false);
            _root.Q("roads-atlas").style.backgroundImage = roads.Atlas;
            _root.Q<Label>("roads-season").text = roads.InSpring ? "Spring • 883" : "Winter • 882";
            _roadMarks.Clear(); _roadRows.Clear(); _rows.Clear(); _badges.Clear();
            void Place(float x, float y, string name, bool big = true)
            {
                var l = Word(_roadMarks, name, "road-place");
                l.EnableInClassList("road-place--big", big);
                Put(l, new Vector2(x, y));
            }
            Place(110, 17, "N"); Place(287, 94, "Grove"); Place(318, 334, "Hall"); Place(184, 390, "Forge");
            Place(360, 428, roads.InSpring ? "Pen" : "Duel", false);
            if (roads.InSpring) Place(399, 506, "Quay", false);
            Place(310, 646, "South road", false); Place(105, 690, "0", false); Place(192, 690, "50 m", false);
            foreach (var corner in new[] { new Vector2(85, 17), new Vector2(511, 17), new Vector2(85, 743), new Vector2(511, 743) }) Put(Part(_roadMarks, "road-stud"), corner);

            for (int i = 0; i <= roads.TaskCount; i++)
            {
                var row = Part(_roadRows, "road-row");
                _rows.Add(row);
                var area = roads.RowArea(i);
                Put(row, area.position);
                row.style.width = area.width; row.style.height = area.height;
                if (i == roads.TaskCount) { Word(row, "Clear waypoint", "road-row__name"); break; }
                bool done = roads.RowDone(i);
                row.EnableInClassList("road-row--done", done);
                row.EnableInClassList("road-row--leave", roads.RowLeaves(i));
                if (done) Part(row, "road-row__tick");
                else Word(row, (i + 1).ToString(), "road-badge");
                Word(row, roads.RowName(i), "road-row__name").AddToClassList("wolf-cinzel");
                Word(row, roads.RowTask(i), "road-row__task");
                if (!done) Word(row, roads.RowMetres(i) + " m", "road-row__metres");
                if (roads.RowTracked(i)) Part(row, "road-row__track");
                var badge = Word(_roadMarks, (i + 1).ToString(), "road-badge");
                Put(badge, roads.RowBadge(i));
                Show(badge, !done);
                _badges.Add(badge);
            }
            _goalStud = Part(_roadMarks, "road-goal");
            _you = Part(_roadMarks, "road-you");
            Put(_you, roads.PlayerSpot);
            _you.style.rotate = new Rotate(roads.PlayerTurn);
        }

        static readonly Color Ink = new Color(.12f, .08f, .05f), Pale = new Color(.98f, .92f, .76f, .85f), Trod = new Color(.62f, .15f, .06f), Gold = new Color(1f, .78f, .36f);

        void DrawRoads(MeshGenerationContext context)
        {
            var roads = _shownRoads;
            if (!roads) return;
            var pen = context.painter2D;
            pen.lineCap = LineCap.Round;
            void Line(Vector2 a, Vector2 b, float width, Color colour)
            {
                pen.lineWidth = width; pen.strokeColor = colour;
                pen.BeginPath(); pen.MoveTo(a); pen.LineTo(b); pen.Stroke();
            }
            Line(new Vector2(111, 719), new Vector2(210, 719), 2.5f, Ink); // the scale: two map pixels a metre
            Line(new Vector2(111, 715), new Vector2(111, 723), 2, Ink);
            Line(new Vector2(210, 715), new Vector2(210, 723), 2, Ink);
            for (int i = 0; i < roads.TaskCount; i++)
                if (!roads.RowDone(i) && (roads.RowBadge(i) - roads.RowPlace(i)).sqrMagnitude > 1)
                {
                    Line(roads.RowBadge(i), roads.RowPlace(i), 1.6f, Ink);
                    Line(roads.RowPlace(i), roads.RowPlace(i) + Vector2.right * .1f, 6, Ink);
                }
            for (int i = 1; i < _walk.Count; i++) Line(_walk[i - 1], _walk[i], 7, Pale);
            float gone = 0; // footsteps: a dash of 7, a gap of 7, carried round the corners
            for (int i = 1; i < _walk.Count; i++)
            {
                Vector2 a = _walk[i - 1], b = _walk[i];
                float length = Vector2.Distance(a, b);
                for (float at = -Mathf.Repeat(gone, 14); at < length; at += 14)
                    if (at + 7 > 0) Line(Vector2.Lerp(a, b, Mathf.Max(0, at) / length), Vector2.Lerp(a, b, Mathf.Min(length, at + 7) / length), 3, Trod);
                gone += length;
            }
            if (roads.PinCursor is Vector2 pin)
                for (int q = 0; q < 4; q++)
                {
                    var axis = q switch { 0 => Vector2.up, 1 => Vector2.down, 2 => Vector2.left, _ => Vector2.right };
                    Line(pin + axis * 7, pin + axis * 17, 6, Ink);
                    Line(pin + axis * 7, pin + axis * 17, 3, Gold);
                }
        }
    }
}
