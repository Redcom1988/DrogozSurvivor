# Paladins Fire Spit audio report

## Result

- `Assets/Audio/drogoz_firespit_explosion.ogg` is a ready-to-use explosion clip. It is a copy of variant `01`.
- `Assets/Audio/drogoz_firespit_explosion_01.ogg` through `_09.ogg` keep all nine random explosion mixes.
- `Assets/Audio/drogoz_firespit_impact.ogg` is the related direct-impact sound.
- All files are Ogg Vorbis, 44.1 kHz, stereo. All files passed a full decode test.
- No C# file or Unity builder file was changed.

## Banks and events

| Input bank | Bank ID | Target event | Event ID |
| --- | --- | --- | --- |
| `ExtractedPaladins/audio_pc/00000000.bnk` | `4223595851` (`0xFBBEF54B`) | `drogoz_sp_loogie_explosion_play` | `1280941741` |
| `ExtractedPaladins/audio_pc/00000000.bnk` | `4223595851` (`0xFBBEF54B`) | `drogoz_sp_loogie_impact_play` | `557709698` |
| `ExtractedPaladins/audio_wep/00000000.bnk` | `1158939070` (`0x451401BE`) | No target event found | None |

Both banks use Wwise version 120. The target events and their WEM files are in `audio_pc`.

## WEM IDs

The explosion event uses this path:

- Event `1280941741`
- Action `431425775`
- Layer container `387062442`
- Base sound `320383910` to WEM `272656276`
- First random group: WEM `217702561`, `721214926`, or `116501439`
- Second random group: WEM `269102585`, `167841832`, or `570146449`

The impact event uses this path:

- Event `557709698`
- Action `993830764`
- Sound `83011424` to WEM `294700420`

| Output file | First random WEM | Second random WEM | Duration |
| --- | --- | --- | --- |
| `drogoz_firespit_explosion_01.ogg` | `217702561` | `269102585` | 2.575 s |
| `drogoz_firespit_explosion_02.ogg` | `217702561` | `167841832` | 2.575 s |
| `drogoz_firespit_explosion_03.ogg` | `217702561` | `570146449` | 2.575 s |
| `drogoz_firespit_explosion_04.ogg` | `721214926` | `269102585` | 2.699 s |
| `drogoz_firespit_explosion_05.ogg` | `721214926` | `167841832` | 2.699 s |
| `drogoz_firespit_explosion_06.ogg` | `721214926` | `570146449` | 2.699 s |
| `drogoz_firespit_explosion_07.ogg` | `116501439` | `269102585` | 5.260 s |
| `drogoz_firespit_explosion_08.ogg` | `116501439` | `167841832` | 5.260 s |
| `drogoz_firespit_explosion_09.ogg` | `116501439` | `570146449` | 5.260 s |

## Conversion commands

Tools used: `wwiser v20260808`, `vgmstream r2168`, and `ffmpeg 9.0.1`.

```bash
python tools/wwiser/wwiser.py -d txt \
  ExtractedPaladins/audio_pc/00000000.bnk \
  ExtractedPaladins/audio_wep/00000000.bnk \
  -dn tools/paladins_audio_banks

python tools/wwiser/wwiser.py -d none \
  ExtractedPaladins/audio_pc/00000000.bnk \
  -g -gf 1280941741 \
  -go tools/paladins_txtp -gw tools/paladins_wem
```

The recipes in `tools/paladins_txtp_variants/` use the `wwiser` output. They fix each random group with `group = -R3>1`, `>2`, or `>3`. This keeps the Wwise layer mix and source volumes.

```bash
./tools/vgmstream/vgmstream-cli.exe -w -i \
  -o tools/rendered_wav/drogoz_firespit_explosion_01.wav \
  tools/paladins_txtp_variants/drogoz_firespit_explosion_217702561_269102585.txtp

ffmpeg -y \
  -i tools/rendered_wav/drogoz_firespit_explosion_01.wav \
  -c:a libvorbis -q:a 5 \
  Assets/Audio/drogoz_firespit_explosion_01.ogg

./tools/vgmstream/vgmstream-cli.exe -w -i \
  -o tools/rendered_wav/drogoz_firespit_impact.wav \
  tools/paladins_txtp/drogoz_sp_loogie_impact_play.txtp

ffmpeg -y \
  -i tools/rendered_wav/drogoz_firespit_impact.wav \
  -c:a libvorbis -q:a 5 \
  Assets/Audio/drogoz_firespit_impact.ogg
```

`ww2ogg` was not needed. `vgmstream` decoded the Wwise Vorbis data directly.

`wwiser` reported one missing Wwise bus because `init.bnk` was not supplied. This did not block the decode. The recipes keep the event's source volumes.
