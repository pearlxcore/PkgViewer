# Pkg Viewer

<img width="1102" height="712" alt="image" src="https://github.com/pearlxcore/PkgViewer/blob/master/screenshot1.png" />

A quick little viewer for PS4 and PS5 packages. Open a package or an image, poke around inside, preview files, and grab what you need - without opening the full PS4/PS5 PKG Tool.

# Support My Work

[![ko-fi](https://github.com/user-attachments/assets/93da7a03-e740-4f79-9add-8b3741239b2f)](https://ko-fi.com/R6R524N7X)

[![paypal](https://user-images.githubusercontent.com/36906814/102657760-39d1ce00-41b1-11eb-96fe-c10e2d9b3f39.png)](https://www.paypal.com/paypalme/pearlxcoree)

# Requirement

- Windows 10 or 11 (64-bit).

The release is a single `PkgViewer.exe` with everything it needs bundled in - no .NET install.

# Features

- Open PS4 `.pkg`, PS5 `.pkg`, and `.ffpfsc`, `.ffpkg`, `.exfat` images.
- Reads community/plaintext (no-auth) PS5 FPKGs as well as standard debug packages.
- A clean overview: title, IDs, version, size, region and more, plus the raw PARAM.SFO / param.json.
- Container internals for packages, and Activities / Executable tabs for PS5.
- Trophies with icons and details, and an Artwork tab for the icon and backgrounds.
- File Browser with a folder tree and list, a search box, and a built-in preview pane (images, text and hex).
- Calculate a single readable file's SHA-256 directly from the File Browser and copy the digest, without extracting it.
- Extract a single file, a folder, or the whole package, with a simple "what if the file already exists" choice.
- Save artwork, or export a metadata report.
- Recent files, a remembered window/column layout, and an optional file-type association.
- Dark, tidy interface (DarkUI).
- Theme selector in the header: choose any built-in theme, or follow PS5 PKG Tool's theme until you pick your own.
- Check for updates from the Help menu, with an optional automatic check on startup.

# How To Use

1. Run `PkgViewer.exe` and pick a package or image - or just drag one onto the window.
2. Walk the tabs: **Overview**, **Package**, **Activities**/**Executable** (PS5), **Trophies**, **File Browser**, **Artwork**.
3. In **File Browser**, double-click a file to preview it, or right-click to copy, reveal or extract.
4. Use **File > Extract All...** to pull out everything.

# Download

Grab the latest version from the [releases page](https://github.com/pearlxcore/PkgViewer/releases/latest), unzip it, and run `PkgViewer.exe`.

# Build

Building from source needs these projects cloned next to this repository (same parent folder, with these exact folder names):

```
git clone https://github.com/pearlxcore/DarkUI
git clone https://github.com/pearlxcore/PS4-PKG-Tool PS4PKGTool
git clone https://github.com/pearlxcore/PS5PKGTool
git clone https://github.com/pearlxcore/PkgViewer
```

Then build with the .NET 10 SDK:

```
dotnet build .\PkgViewer.slnx -c Release
```

# Screenshots

<img width="1102" height="712" alt="image" src="https://github.com/pearlxcore/PkgViewer/blob/master/screenshot1.png" />
<img width="1102" height="712" alt="image" src="https://github.com/pearlxcore/PkgViewer/blob/master/screenshot2.png" />
<img width="1102" height="712" alt="image" src="https://github.com/pearlxcore/PkgViewer/blob/master/screenshot3.png" />
<img width="1102" height="712" alt="image" src="https://github.com/pearlxcore/PkgViewer/blob/master/screenshot4.png" />

# License

GPL-3.0.

# Credit

- [Robin Perris](https://github.com/RobinPerris/DarkUI)
- [SvenGDK](https://github.com/SvenGDK/LibProsperoPKG)
- PSBrew / Renan Barreto
- kerrdec97
- strongt1me
- Sony
