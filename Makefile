
// build all production exports
build-all:
	build-windows build-linux

// build windows production build
build-windows:
	godot --headless "" --export-release "Linux" "./build/gothica_romantic.x86_64"

// build Linux production build
build-linux:
	godot --headless "" --export-release "Windows Desktop" "./build/gothica_romantic.exe"