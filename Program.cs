// ===== COPIED FROM EXERCISE 1 (STEP 2 & 3 COMBINED) =====

// --- Part 1: The Region Checks ---
string? region = null;

string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");


// --- Part 2: The Student Profile Variables ---
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m; 
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;


// --- Part 3: The Missing Print Commands ---
Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");





Console.WriteLine("EXERCISE 2 OUTPUT:");

// Legacy implementation — the bug that caused the audit failure
double grantPerStudent = 1999.99;
double totalAllocation = grantPerStudent * 100_000;

Console.WriteLine($"Total allocated (double): {totalAllocation}");

Console.WriteLine("\n--------------------------------------------");
Console.WriteLine("EXERCISE OUTPUT:");

// Fixed implementation — exact financial math using 'decimal'
decimal grantPerStudentDecimal = 1999.99m; // Notice the 'm' suffix
decimal totalAllocationDecimal = grantPerStudentDecimal * 100_000m;

Console.WriteLine($"Total allocated (decimal): {totalAllocationDecimal}");

// This forces the computer to show 2 decimal places to see if there is a drift
Console.WriteLine($"Total allocated (formatted double): {totalAllocation:F2}");
Console.WriteLine($"Total allocated (formatted decimal): {totalAllocationDecimal:F2}");


