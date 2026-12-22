// x64 Native Tools prompt: cl /std:c++20 /EHsc /O2 /MT /LD WolfSpeech.cpp WindowsApp.lib ole32.lib
// Copy WolfSpeech.dll to unity/Assets/Plugins/x86_64 before starting Unity.
#include <objbase.h>
#include <winrt/Windows.Foundation.Collections.h>
#include <winrt/Windows.Media.SpeechSynthesis.h>
#include <winrt/Windows.Storage.Streams.h>
#include <algorithm>
using namespace winrt;
using namespace Windows::Media::SpeechSynthesis;

// Called on a managed worker. Return the installed voice's WAV stream to Unity for mixing.
extern "C" __declspec(dllexport) int SpeakLine(wchar_t const* line, int female, int variant, unsigned char* bytes, int capacity) noexcept {
    auto hr = CoInitializeEx(nullptr, COINIT_MULTITHREADED);
    int count = 0;
    try {
        SpeechSynthesizer synth;
        int best = -1;
        for (auto voice : synth.AllVoices()) {
            auto lang = voice.Language();
            if (std::wstring_view(lang).substr(0,2) != L"en") continue;
            int score = 4 * ((voice.Gender() == VoiceGender::Female) == bool(female))
                + 2 * (lang == L"en-GB") + (std::wstring_view(voice.DisplayName()).find(variant ? L"Susan" : L"Hazel") != std::wstring_view::npos);
            if (score > best) { synth.Voice(voice); best = score; }
        }
        if (best >= 0) {
            auto stream = synth.SynthesizeTextToStreamAsync(line).get();
            auto size = stream.Size();
            if (size && size <= unsigned(capacity)) {
                Windows::Storage::Streams::DataReader reader(stream.GetInputStreamAt(0));
                if (reader.LoadAsync(unsigned(size)).get() == size) {
                    reader.ReadBytes({bytes,bytes+size});
                    count = int(size);
                }
            }
        }
    } catch (...) {}
    if (SUCCEEDED(hr)) CoUninitialize();
    return count;
}