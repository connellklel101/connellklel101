/* The Wolf of Two Bloods — Game.Characters
 * Every speaker id from ENGINE.md section 4: display name, name colour, portrait id, title,
 * and a short journal bio. Bios only say what the player knows when the entry unlocks.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;

  var C = {
    aldric_child: {
      name: 'Aldric', color: '#9fc3e6', portrait: 'aldric_child', title: 'Son of Ealdorman Eadwulf',
      bio: 'Eight winters old, quick with a wooden sword and quicker with his mouth. Heir to the hall of Haldwick on the Northumbrian coast, and certain that nothing on God\u2019s earth could ever take it from him.'
    },
    ulfr_teen: {
      name: 'Ulfr', color: '#d9a066', portrait: 'ulfr_teen', title: 'Sigtrygg\u2019s Fosterling',
      bio: 'Sixteen, lean as a winter wolf, side-braided like any Danish boy. He speaks Norse without an accent now, and dreams in it most nights. Some nights, he still dreams in English.'
    },
    ulfr: {
      name: 'Ulfr', color: '#e0a35a', portrait: 'ulfr', title: 'Ulfr Sigtryggsson',
      bio: 'Born Aldric of Haldwick, raised Ulfr among the Danes. Twenty-three winters, eleven shield-walls, a white scar across one palm. Sigtrygg calls him son. Others in the Great Army call him the Saxon dog when they think he cannot hear.'
    },
    eadwulf: {
      name: 'Eadwulf', color: '#6f9ad8', portrait: 'eadwulf', title: 'Ealdorman of Haldwick',
      bio: 'Your father. A broad, steady man with a gold torc and a stubborn streak as old as Haldwick\u2019s walls. He has never paid tribute to anyone, Pict, Mercian or heathen, and does not mean to start now.'
    },
    osric: {
      name: 'Osric', color: '#7fbf7a', portrait: 'osric', title: 'Brother of the Ealdorman',
      bio: 'Your father\u2019s younger brother: handsome, soft-spoken, always beautifully dressed in green. He wears a silver ring shaped like a boar\u2019s head and argues that silver is cheaper than blood.'
    },
    hooded_man: {
      name: 'Hooded Man', color: '#a6a0b4', portrait: 'hooded_man', title: 'A Stranger in a Saxon Cloak',
      bio: 'A man in a deep Saxon hood, his face always in shadow. Moonlight caught a glint of silver on his hand. Whoever he is, he speaks English like a nobleman and deals with Danes like a merchant.'
    },
    leofrun_child: {
      name: 'Leofrun', color: '#f0c27a', portrait: 'leofrun_child', title: 'Your Little Sister',
      bio: 'Four years old, fair-braided, utterly fearless. She follows you everywhere and reports every crime the hall dog Hwita commits, usually while laughing too hard to finish the sentence.'
    },
    cenwulf: {
      name: 'Cenwulf', color: '#b9a37a', portrait: 'cenwulf', title: 'Shield-Man of Eadwulf',
      bio: 'Your father\u2019s oldest shield-man, grey-streaked and patient. He teaches you the sword with wooden blades and worse jokes. "The sharp end belongs to the other fellow" is the first lesson, and he swears it is the only one that matters.'
    },
    cenwulf_old: {
      name: 'Cenwulf', color: '#b9a37a', portrait: 'cenwulf_old', title: 'The Old Man in Chains',
      bio: 'A gaunt Saxon captive with an iron collar and a long grey beard, taken in the spring raid on St. Cuthred\u2019s, where he kept the gate. He knew your scar before he knew your face. He believes the postern at Haldwick was opened from the inside.'
    },
    hrolf: {
      name: 'Hrolf', color: '#d0503c', portrait: 'hrolf', title: 'Hrolf Bone-Breaker',
      bio: 'A war-leader of the Great Army: huge, black-bearded, a scar running through one eye. Men follow him because he wins, and because the ones who stopped following him are no longer around to complain.'
    },
    sigtrygg: {
      name: 'Sigtrygg', color: '#c8c2b0', portrait: 'sigtrygg', title: 'Jarl Sigtrygg the Grey',
      bio: 'A Danish jarl with a grey beard in two braids and more scars than he bothers to count. He carried a Saxon boy out of a burning hall and named him Ulfr. Warm, hard and proud, he is the only father you have had for fifteen years.'
    },
    eydis: {
      name: 'Eydis', color: '#e8784a', portrait: 'eydis', title: 'Shieldmaiden, Daughter of Sigtrygg',
      bio: 'Sigtrygg\u2019s daughter, your foster sister, red-gold braids and a painted shield. She has beaten you at almost everything since you were both children, and the one time you won at knife-throwing she still insists she let you.'
    },
    bjarki: {
      name: 'Bjarki', color: '#6fb6d8', portrait: 'bjarki', title: 'Nephew of Hrolf',
      bio: 'A cocky young Dane with shaved sides and blue tattoo lines. Hrolf\u2019s sister\u2019s son, fast with an axe and faster with an insult. He has never forgiven you for being a Saxon, or for being better than him.'
    },
    bjarki_brother: {
      name: 'Bjarki\u2019s Brother', color: '#5a95b3', portrait: 'bjarki_brother', title: 'Kin of Hrolf',
      bio: 'Heavier, older, quieter than Bjarki, with the same blue lines on his arms. Where Bjarki boasted, this one simply waits. Among the Danes, a debt of blood is never forgotten, only postponed.'
    },
    wynstan: {
      name: 'Brother Wynstan', color: '#c7a6e0', portrait: 'wynstan', title: 'Monk of St. Cuthred\u2019s',
      bio: 'A young monk with a tonsure, a brown habit and a tongue sharper than any seax. He faced a raider with a candlestick and heard Northumbria in your voice within three words. He reads, he writes, and he cannot stop himself from saying what he thinks.'
    },
    saxon_boy: {
      name: 'Saxon Boy', color: '#b7b0a0', portrait: 'saxon_boy', title: 'A Farm Boy',
      bio: 'A Saxon farm boy of sixteen, filthy and shaking, holding a pitchfork like it could save him. He has a mother and two sisters. He told you so in English, a language none of the other raiders understood.'
    },
    gytha: {
      name: 'Gytha', color: '#d6a2a2', portrait: 'gytha', title: 'Thrall of Sigtrygg\u2019s Steading',
      bio: 'A Saxon thrall in her thirties with an iron collar and a headscarf. She keeps her eyes down and her ears open. Little happens on the steading that Gytha does not hear about first.'
    },
    thorvald: {
      name: 'Thorvald', color: '#b5d1a0', portrait: 'thorvald', title: 'Thorvald the Godi',
      bio: 'An old pagan priest with a white beard, an antlered hood and a staff cut with runes. He keeps the sacred grove and speaks for the gods at blots and holmgangs. He says the gods are always watching, and always owed.'
    },
    arnbjorn: {
      name: 'Arnbjorn', color: '#e0c25a', portrait: 'arnbjorn', title: 'Jarl Arnbjorn',
      bio: 'An old jarl heavy with gold arm-rings, who speaks for the Great Army at the Thing in Jorvik. He has outlived three kings and most of his enemies, and he weighs every word as if it cost him silver.'
    },
    wulfstan: {
      name: 'Wulfstan', color: '#8fb0b8', portrait: 'wulfstan', title: 'Fisherman of Haldwick',
      bio: 'A weathered old fisherman in a woollen cap who lives in a hut beneath the Haldwick cliffs. He has watched the sea, the hall and the men in it for longer than most people have been alive.'
    },
    beornoth: {
      name: 'Beornoth', color: '#7f9fd0', portrait: 'beornoth', title: 'Thegn of Wessex',
      bio: 'A gruff Saxon thegn in a spangenhelm with a thick brown beard. He fights like a bull and talks like one too. He serves the king of Wessex and has no love for Danes, Northumbrians, or men who are a little of both.'
    },
    dane_warrior: {
      name: 'Dane', color: '#c98a6a', portrait: 'dane_warrior', title: 'Warrior of the Great Army',
      bio: 'One of the thousands of Danish warriors who came west for land, silver and fame. Every one of them has a name, a ship and a story. Most of them would gladly tell you all three.'
    },
    dane_woman: {
      name: 'Danish Woman', color: '#d4a28a', portrait: 'dane_woman', title: 'Woman of the Settlements',
      bio: 'The Danes did not only bring axes. They brought wives, daughters, cattle and seed-corn, and they mean to stay. The women of the steadings run the farms while the men go raiding.'
    },
    saxon_warrior: {
      name: 'Saxon', color: '#8aa6cc', portrait: 'saxon_warrior', title: 'Fyrdman',
      bio: 'A Saxon farmer called up to the fyrd with a spear, a shield and whatever courage he could find. He would much rather be bringing in the harvest.'
    },
    saxon_monk: {
      name: 'Monk', color: '#b9a3cf', portrait: 'saxon_monk', title: 'Brother of the Church',
      bio: 'A monk in a brown habit, sworn to prayer, labour and books. To the Danes the monasteries are treasure-houses with no walls. To the monks they are the whole world.'
    },
    saxon_villager: {
      name: 'Villager', color: '#a7b58f', portrait: 'saxon_villager', title: 'Saxon Farmer',
      bio: 'A Saxon farmer with mud to the knee. Kings come and go, Danes come and go, and the barley still has to be cut before the rain.'
    },
    dane_settler: {
      name: 'Settler', color: '#c2a878', portrait: 'dane_settler', title: 'Danish Farmer',
      bio: 'A Dane who has swapped the oar for the plough, at least for now. He farms land that a Saxon farmed before him, and he does not like to think about where that Saxon went.'
    },
    thrall: {
      name: 'Thrall', color: '#9c948a', portrait: 'thrall', title: 'Bonded Slave',
      bio: 'A thrall: taken in a raid or born in a collar. Thralls are bought, sold and worked to death on both sides of the war, and nobody writes down their names.'
    },
    boar: {
      name: 'Hagwood Boar', color: '#a0703c', portrait: 'boar', title: 'Beast of the Hagwood',
      bio: 'A boar the size of a pony with tusks like curved seaxes. It has gored two hunters and a plough-ox. The settlers say it is no natural animal, and they leave offerings at the edge of the wood.'
    },
    wolf: {
      name: 'Wolf', color: '#a9b4bf', portrait: 'wolf', title: 'Grey Wolf',
      bio: 'A grey wolf, lean with winter hunger. The Danes say wolves are Odin\u2019s hounds. The Saxons say they are the devil\u2019s. The wolves do not seem to care either way.'
    }
  };

  /* Speaker resolution: 'player' -> state.playerName with an age-appropriate portrait. */
  Object.defineProperty(C, 'resolve', {
    enumerable: false,
    value: function (who, nameOverride) {
      var st = Game.state || {};
      if (who === 'player') {
        var age = st.playerAge || 'child';
        var pid = age === 'child' ? 'aldric_child' : age === 'teen' ? 'ulfr_teen' : 'ulfr';
        var base = C[pid];
        return { id: pid, name: nameOverride || st.playerName || base.name, color: base.color, portrait: pid,
          title: base.title, isPlayer: true };
      }
      if (!who || who === 'narrator') return { id: 'narrator', name: '', color: '#e8dcc0', portrait: null };
      var c = C[who];
      if (!c) return { id: who, name: nameOverride || String(who).replace(/_/g, ' '), color: '#e8dcc0', portrait: who, unknown: true };
      return { id: who, name: nameOverride || c.name, color: c.color, portrait: c.portrait || who, title: c.title };
    }
  });

  Game.Characters = C;
})();
