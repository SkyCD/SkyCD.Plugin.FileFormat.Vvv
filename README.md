[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.Vvv?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.Vvv?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Vvv/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.Vvv/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Vvv/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.Vvv/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Vvv/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Virtual Volumes View Fileformats (readonly)

[Virtual Volumes View](https://www.fsoft.it/VVV/) (VVV) is a free program that catalogs the files on
your CDs, DVDs and other removable discs, so you can search what you own without the disc in the
drive. This plugin lets SkyCD open what VVV saved: a plain text export, or a backup file
(`*.vvvbk`). Both open read-only, so SkyCD never changes the file you picked and cannot save this
format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Virtual Volumes View Fileformats (readonly)" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.Vvv.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Vvv/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, the text reader library `CsvHelper.dll` and the database client
   library `FirebirdSql.Data.FirebirdClient.dll`) into a new folder under your SkyCD plugin folder
   (set under **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK
   assembly, because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **VVV Export (*.csv)** or
**VVV Backup (*.vvvbk)**, and pick a file, for example `my-discs.csv` or `backup.vvvbk`. SkyCD loads
it as a catalog. The plugin adds no settings page and no window of its own.

Reading a backup file needs one more thing on your computer. VVV writes backups with
[Firebird](https://www.firebirdsql.org/), a database program, and the plugin does not include its
engine. Put a Firebird 5 distribution in a `firebird/v5` folder next to SkyCD or next to the plugin,
in the `SkyCD/firebird/v5` folder inside your local application data folder, or point the
`SKYCD_FIREBIRD_ENGINE` variable at the folder that holds `fbclient.dll` and
`plugins/engine13.dll`. Text exports open without any of this.

## What this plugin supports

From a text export (`.csv`, `.tsv` or `.txt`), where the columns are separated by a comma, a tab or
a pipe, and the header row may be missing or written in another language:

- **Discs**: each volume named in the export becomes a top level entry, for example `Family photos`.
- **Folders**: folder names are rebuilt from the paths in the export, so a file at
  `Music/Best of/Track01.mp3` lands under `Music` and then under `Best of`.
- **Files**: one entry per row, with the name and size that VVV recorded.
- **Stored details** on Properties (`Alt+Enter`): `Extension`, `LastModified` kept as the text VVV
  wrote it, `Description`, `VvvVolume` naming the disc a file came from, and `PhysicalPath` on
  entries from a virtual folder export.

From a backup file (`*.vvvbk`):

- **Discs** as above, plus `PhysicalPath`, `Description`, `CatalogDate` and `LastUpdateDate`, and
  `VvvSource` (the name of the backup file), `VvvVolumeId` and `VvvSchemaVersion`.
- **Folders and files** as above, each also carrying `VvvPathId` or `VvvFileId`, the identifier the
  backup uses for it.
- **Virtual folders**, the arrangement you built in VVV by placing files from different discs into
  one folder. They keep their places, and a folder you placed in more than one spot shows up again
  at each extra spot.
- **Music details** for audio files when the backup holds them: `Title`, `Artist`, `Album`, `Genre`,
  `Year`, `TrackNumber`, `Comment`, `Bitrate`, `SampleRate`, `Channels` and `AudioDuration`.

## Not supported

- **Saving back**: SkyCD cannot write or export these files. A backup is restored into a temporary
  folder that is removed when the import finishes, and the file you picked is only read.
- **VVV catalog files** (`*.vvv`): not imported.
- **Old or new backup versions**: only database schema versions 14 to 23 open; anything else reports
  an unsupported version.
- **Oversized imports**: a backup over 4 GiB, or one holding more than 2,000,000 rows, stops with an
  error. A folder chain deeper than 256 levels stops there, and the folder is placed directly under
  its disc or at the top of the catalog.
- **Text exports that are not UTF-8**, and files whose columns do not form the six column or seven
  column VVV layout: SkyCD reports that the export does not identify a unique table layout.
- **Records that cannot be placed**: a text export row with no disc name, no file name, or a size
  that is not a number is left out, and a backup entry whose disc or folder is missing is left out
  too. A text export with nothing left to import fails instead of loading an empty catalog.
- **Empty folders** from a text export. The export lists files only, so a folder appears only where
  a file sits inside it.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses:

- [CsvHelper](third-party-licenses/CsvHelper) (MS-PL OR Apache-2.0)

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Vvv/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK` and `SkyCD.Testing` packages, so no SkyCD checkout is
  needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.Vvv/SkyCD.Plugin.FileFormat.Vvv.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.Vvv.Tests/SkyCD.Plugin.FileFormat.Vvv.Tests.csproj -c Release

  The tests read the sample text exports under `tests/SkyCD.Plugin.FileFormat.Vvv.Tests/Fixtures/Vvv`
  and map a backup they assemble in memory, so running them needs neither a VVV installation nor a
  Firebird engine.