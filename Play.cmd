@echo off
cd /d "%~dp0"
dotnet run --project tools/BrilliantWorld.SimLab -- %*
if errorlevel 1 pause
