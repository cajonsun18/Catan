namespace Catan.Core.Enums;

public enum GamePhase
{
    SetupSettlement,  // Gründungsphase: Siedlung setzen
    SetupRoad,        // Gründungsphase: Straße setzen
    RollDice,         // Zugbeginn: Würfeln
    MainTurn,         // Hauptphase: Bauen, Handeln, Zug beenden
    MoveRobber,       // Nach einer 7: Räuber versetzen
    GameOver          // Jemand hat 10 Siegpunkte erreicht
}