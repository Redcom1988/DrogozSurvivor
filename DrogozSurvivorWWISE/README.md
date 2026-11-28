# Drogoz Wwise project

Wwise version: `2023.1.8.8601`

The project contains 117 play events for Rocket Launcher, Fire Spit, Thrust, Salvo, footsteps, and Booster audio.

## Rebuild

1. Start a WwiseConsole WAAPI server for `DrogozSurvivorWWISE.wproj` on port `8091`.
2. Run:

   ```bash
   python tools/build_wwise_audio.py
   ```

3. Generate the bank:

   ```bash
   WwiseConsole generate-soundbank DrogozSurvivorWWISE.wproj --bank DrogozSoundbank --platform Windows --language SFX --clear-audio-file-cache --save
   ```

4. Copy `GeneratedSoundBanks/Windows/DrogozSoundbank.bnk` to `Assets/Audio/DrogozSoundbank.bnk`.

The mod loads the bank from `SoundBanks/DrogozSoundbank.bnk` next to the DLL.
