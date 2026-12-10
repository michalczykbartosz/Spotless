namespace Spotless.Api.Data.Entities;

// Role z notatki 19.11 (Autoryzacja)
public enum UserRole { Driver, PrivateOwner, CompanyManager, Security, Consultant, Admin }

public enum SpotType { Standard, Disabled, EvCharging, Garage }
public enum SpotStatus { Active, Suspended, Inactive }

public enum AvailabilityKind { Available, Blocked }
public enum AvailabilitySource { Owner, CompanyRule }

public enum ReservationType { Rental, EmployeeAssignment, Replacement }
public enum ReservationStatus { PendingPayment, Paid, Active, Completed, Cancelled, Expired }

public enum PaymentOperation { Charge, DepositHold, DepositRelease, Penalty, Refund, Payout }
public enum PaymentMethod { Blik, ApplePay, GooglePay, Card, BankTransfer }
public enum PaymentStatus { Pending, Succeeded, Failed }

public enum PhotoStage { CheckIn, CheckOut, Incident }

// Moduł Osoby 4 (szlaban)
public enum AccessDirection { Entry, Exit }
[Flags] public enum EntryMode { None = 0, Lpr = 1, Pin = 2, App = 4 }
public enum PermissionStatus { Active, Revoked, Expired }
public enum VehiclePresence { Outside, Inside }
public enum OpenSource { Lpr, App, Manual, Operator, Pin }
public enum EntryResult { Opened, Denied }

public enum IncidentType { SpotOccupied, Damage, Overstay }
// Osoba 5: Open = przyjęte, ProposalOffered = kierowca dostał propozycje miejsc zastępczych,
// Escalated = u konsultanta (brak GPS, limit, brak wolnych miejsc), Unjustified = nadużycie po kontroli
public enum IncidentStatus { Open, InProgress, Resolved, Rejected, ProposalOffered, Escalated, Unjustified }
public enum IncidentResolver { System, Consultant }
