// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. const მნიშვნელობები (უფასო წუთები, ფასდაკლებები, ლიმიტები, ღამის საფასური...)
const decimal CarRate = 2.00m;
const decimal MotorcycleRate = 1.00m;
const decimal BusRate = 5.00m;
const decimal TruckRate = 7.00m;

const decimal WeekendDiscount = 50;
const decimal RegularCustumerDiscount = 10;
const decimal ElectricVehicleDiscount = 15;
const decimal MaxDiscount = 70;

const decimal MaxPrice = 20.00m;
const decimal NightPrice = 3.00m;

const int FreeTime = 15;
const int DayDuration = 720;
const int MinutesPerHour = 60;

decimal finalPrice = 0;
decimal totalDiscount = 0;
decimal basePrice = 0;
int chargedHours = 0;
decimal nightPrice = 0;

string dayType = "";
string vehicle = "";

// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით
Console.Write("Vehicle Type (1-4): ");
string vehicleTypeInput = Console.ReadLine();

Console.Write("Weekday (1-7): ");
string weekdayInput = Console.ReadLine();

Console.Write("Parking Duration (minutes)): ");
string parkingDurationInput = Console.ReadLine();

Console.Write("Regular custumer (1-Yes, 0-No): ");
string regularCustumerInput = Console.ReadLine();

Console.Write("Electric vehicle  (1-Yes, 0-No): ");
string electricVehicleInput = Console.ReadLine();

if (!int.TryParse(vehicleTypeInput, out int vehicleType) ||
    !int.TryParse(weekdayInput, out int weekday) ||
    !int.TryParse(parkingDurationInput, out int parkingDuration) ||
    !int.TryParse(regularCustumerInput, out int regularCustumer) ||
    !int.TryParse(electricVehicleInput, out int electricVehicle))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი — switch expression
// 4. დაწყებული საათების დათვლა — %
// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is
if (parkingDuration < 1 || parkingDuration > 1440)
{
    Console.WriteLine(" Parking duration must be between 1 and 1440 minutes.");
    return;
}
else if (parkingDuration > DayDuration)
{
    nightPrice = NightPrice;
}

if (parkingDuration > FreeTime)
{
    chargedHours = parkingDuration / MinutesPerHour + (parkingDuration % MinutesPerHour > 0 ? 1 : 0);
}

if (regularCustumer != 0 && regularCustumer != 1)
{
    Console.WriteLine("Regular customer value must be 1 or 0.");
    return;
}

if (electricVehicle != 0 && electricVehicle != 1)
{
    Console.WriteLine(" Electric  customer value must be 1 or 0.");
    return;
}

if (regularCustumer == 1)
{
    totalDiscount += RegularCustumerDiscount;
}

switch (vehicleType)
{
    case 1:
        vehicle = "Car";
        basePrice = CarRate * chargedHours;
        break;
    case 2:
        vehicle = "Motorcycle";
        basePrice = MotorcycleRate * chargedHours;
        break;
    case 3:
        vehicle = "Bus";
        basePrice = BusRate * chargedHours;
        break;
    case 4:
        vehicle = "Truck";
        basePrice = TruckRate * chargedHours;
        break;
    default:
        Console.WriteLine("Vehicle type must be between 1 and 4.");
        return;
}

if (electricVehicle == 1 && vehicle != "Bus" && vehicle != "Truck")
{
    totalDiscount += ElectricVehicleDiscount;
}

switch (weekday)
{
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
        dayType = "Workday";
        break;
    case 6:
    case 7:
        dayType = "Weekend";
        totalDiscount += WeekendDiscount;
        break;
    default:
        Console.WriteLine("Weekday must be between 1 and 7.");
        return;
}

totalDiscount = totalDiscount > MaxDiscount ? MaxDiscount : totalDiscount;

finalPrice = (basePrice + nightPrice) * ((100 - totalDiscount) / 100);

finalPrice = finalPrice > MaxPrice ? MaxPrice : finalPrice;

// 6. შედეგის დაბეჭდვა — String Interpolation
Console.WriteLine();
Console.WriteLine($"Vehicle: {vehicle}");
Console.WriteLine($"Day Type: {dayType}");
Console.WriteLine($"Charged Hours: {chargedHours}");
Console.WriteLine();
Console.WriteLine($"Base Price: {basePrice}");
Console.WriteLine($"Night Service Fee: {nightPrice}");
Console.WriteLine($"Total Discount: {totalDiscount}%");
Console.WriteLine();
Console.WriteLine($"Final Price: {finalPrice}");