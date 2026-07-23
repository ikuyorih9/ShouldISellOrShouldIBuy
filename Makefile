# Este Makefile foi montado com ajuda de Inteligência Artificial!

PROJECT = src/App/App.csproj

# COMANDOS DE BUILD

build-debug:
	dotnet build $(PROJECT) -c Debug

build-release:
	dotnet build $(PROJECT) -c Release

build-exe:
	dotnet publish $(PROJECT) -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=None
	copy /Y "src\App\bin\Release\net10.0\win-x64\publish\App.exe" "ShouldISellOrShouldIBuy.exe"

build: build-debug build-release build-exe

# COMANDOS DE EXECUÇÃO

run-debug:
	dotnet run --project $(PROJECT) -c Debug -- $(ARGS)

run-release:
	dotnet run --project $(PROJECT) -c Release -- $(ARGS)

# COMANDOS DE LIMPEZA

clean:
	dotnet clean $(PROJECT) -c Debug
	dotnet clean $(PROJECT) -c Release
	if exist "ShouldISellOrShouldIBuy.exe" del "ShouldISellOrShouldIBuy.exe"
