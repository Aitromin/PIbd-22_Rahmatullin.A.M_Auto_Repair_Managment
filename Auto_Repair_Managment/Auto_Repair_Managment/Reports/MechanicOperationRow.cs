namespace Auto_Repair_Managment.Reports;

public sealed record MechanicOperationRow(
    DateTime Date,
string DateText,
string Operation,
string MechanicName,
string ClientName,
string CarName,
string WorkTypeName,
decimal? NormHours,
decimal? Cost);