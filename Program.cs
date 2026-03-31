using NLog;
using System.Reflection;
using System.Text.Json;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

// deserialize mario json from file into List<Mario>
string marioFileName = "mario.json";
string dkFileName = "dk.json";
string streetFighterFileName = "streetfighter.json";
List<Mario> marios = [];
List<DK> dks = [];
List<StreetFighter> streetFighters = [];
// check if file exists
if (File.Exists(marioFileName))
{
  marios = JsonSerializer.Deserialize<List<Mario>>(File.ReadAllText(marioFileName))!;
  logger.Info($"File deserialized {marioFileName}");
}
if (File.Exists(dkFileName))
{
  dks = JsonSerializer.Deserialize<List<DK>>(File.ReadAllText(dkFileName))!;
  logger.Info($"File deserialized {dkFileName}");
}
if (File.Exists(streetFighterFileName))
{
  streetFighters = JsonSerializer.Deserialize<List<StreetFighter>>(File.ReadAllText(streetFighterFileName))!;
  logger.Info($"File deserialized {streetFighterFileName}");
}

do
{
  // display choices to user
  Console.WriteLine("1) Display Mario Characters");
  Console.WriteLine("2) Add Mario Character");
  Console.WriteLine("3) Remove Mario Character");
  Console.WriteLine("4) Display Donkey Kong Characters");
  Console.WriteLine("5) Add Donkey Kong Character");
  Console.WriteLine("6) Remove Donkey Kong Character");
  Console.WriteLine("7) Display Street Fighter Characters");
  Console.WriteLine("8) Add Street Fighter Character");
  Console.WriteLine("9) Remove Street Fighter Character");
  Console.WriteLine("Enter to quit");

  // input selection
  string? choice = Console.ReadLine();
  logger.Info("User choice: {Choice}", choice);

  if (choice == "1")
  {
    // Display Mario Characters
    foreach(var c in marios)
    {
      Console.WriteLine(c.Display());
    }
  }
  else if (choice == "2")
  {
    // Add Mario Character
    // Generate unique Id
    Mario mario = new()
    {
      Id = marios.Count == 0 ? 1 : marios.Max(c => c.Id) + 1
    };
    InputCharacter(mario);
    // Add Character
    marios.Add(mario);
    File.WriteAllText(marioFileName, JsonSerializer.Serialize(marios));
    logger.Info($"Character added: {mario.Name}");
  }
  else if (choice == "3")
  {
    // Remove Mario Character
    RemoveCharacter(marios, marioFileName, logger);
  }
  else if (choice == "4")
  {
    // Display Donkey Kong Characters
    foreach(var c in dks)
    {
      Console.WriteLine(c.Display());
    }
  }
  else if (choice == "5")
  {
    // Add Donkey Kong Character
    // Generate unique Id
    DK dk = new()
    {
      Id = dks.Count == 0 ? 1 : dks.Max(c => c.Id) + 1
    };
    InputCharacter(dk);
    // Add Character
    dks.Add(dk);
    File.WriteAllText(dkFileName, JsonSerializer.Serialize(dks));
    logger.Info($"Character added: {dk.Name}");
  }
  else if (choice == "6")
  {
    // Remove Donkey Kong Character
    RemoveCharacter(dks, dkFileName, logger);
  }
  else if (choice == "7")
  {
    // Display Street Fighter Characters
    foreach(var c in streetFighters)
    {
      Console.WriteLine(c.Display());
    }
  }
  else if (choice == "8")
  {
    // Add Street Fighter Character
    // Generate unique Id
    StreetFighter sf = new()
    {
      Id = streetFighters.Count == 0 ? 1 : streetFighters.Max(c => c.Id) + 1
    };
    InputCharacter(sf);
    // Add Character
    streetFighters.Add(sf);
    File.WriteAllText(streetFighterFileName, JsonSerializer.Serialize(streetFighters));
    logger.Info($"Character added: {sf.Name}");
  }
  else if (choice == "9")
  {
    // Remove Street Fighter Character
    RemoveCharacter(streetFighters, streetFighterFileName, logger);
  }
  else if (string.IsNullOrEmpty(choice))
  {
    break;
  }
  else
  {
    logger.Info("Invalid choice");
  }
} while (true);

logger.Info("Program ended");

static void InputCharacter(Character character)
{
  Type type = character.GetType();
  PropertyInfo[] properties = type.GetProperties();
  var props = properties.Where(p => p.Name != "Id");
  foreach (PropertyInfo prop in props)
  {
    if (prop.PropertyType == typeof(string))
    {
      Console.WriteLine($"Enter {prop.Name}:");
      prop.SetValue(character, Console.ReadLine());
    } else if (prop.PropertyType == typeof(List<string>)) {
      List<string> list = [];
      do {
        Console.WriteLine($"Enter {prop.Name} or (enter) to quit:");
        string response = Console.ReadLine()!;
        if (string.IsNullOrEmpty(response)){
          break;
        }
        list.Add(response);
      } while (true);
      prop.SetValue(character, list);
    }
  }
}

static void RemoveCharacter<T>(List<T> characters, string fileName, Logger logger) where T : Character
{
  Console.WriteLine("Enter the Id of the character to remove:");
  if (UInt32.TryParse(Console.ReadLine(), out UInt32 Id))
  {
    T? character = characters.FirstOrDefault(c => c.Id == Id);
    if (character == null)
    {
      logger.Error($"Character Id {Id} not found");
    }
    else
    {
      characters.Remove(character);
      File.WriteAllText(fileName, JsonSerializer.Serialize(characters));
      logger.Info($"Character Id {Id} removed");
    }
  }
  else
  {
    logger.Error("Invalid Id");
  }
}
