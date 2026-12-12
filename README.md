Linux - bash one liner

App uses `Environment.CurrentDirectory`, so executing `dotnet run` should be performed in the same directory where `Input/source.txt` is placed. \
In order to user another source, just replace `source.txt` with another file (must use the same name - `source.txt`)
```
git clone https://github.com/Needlide/PortaOnePuzzle/ && \
cd PortaOnePuzzle && \
cd PortaOne_Puzzle_Lytvyniuk && \
dotnet run
```
