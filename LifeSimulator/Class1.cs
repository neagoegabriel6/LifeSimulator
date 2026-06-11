//# LifeSimulator.cs - Noua bază (Partea 1)

//## Obiective

//*Compatibil ScriptHookVDotNet 3
//* Fără `Newtonsoft.Json`
//* Fără `Notification.Show`
//* Fără `World.CurrentDayTime`
//* Fără API-uri depreciate
//* Fără DLL-uri suplimentare
//* Salvare proprie în fișier text
//* Totul într-un singur `LifeSimulator.cs`

//## Using-uri

//```csharp
using GTA;
using GTA.Math;
using GTA.Native;
using GTA.UI;

using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;



public static class LSPaths
{
    public const string Folder =
        "scripts\\LifeSimulator\\";

    public const string SaveFile =
        "scripts\\LifeSimulator\\player.ini";
}

public class LifeSimulator : Script
{
    public LifeSimulator()
    {
        dealer = new DealerManager();
        dealer.Initialize();
        Tick += OnTick;
        Interval = 10;
    }

    private void OnTick(object sender, EventArgs e)
    {
        dealer.Update();
    }
}




// ======================================================
// DEALERSHIP
// ======================================================

public class DealerVehicle
{
    public VehicleHash Model;

    public int Price;

    public int Mileage;

    public bool NewVehicle;

    public Vehicle SpawnedVehicle;

    public Vector3 Position;

    public float Heading;
}

public class DealerManager
{
    public List<DealerVehicle> Vehicles =
        new List<DealerVehicle>();

    private Random random =
        new Random();

    private readonly VehicleHash[] Pool =
    {
        VehicleHash.Adder,
        VehicleHash.Buffalo,
        VehicleHash.Sultan,
        VehicleHash.Comet2,
        VehicleHash.Baller,
        VehicleHash.Futo,
        VehicleHash.Dominator,
        VehicleHash.Prairie,
        VehicleHash.Penumbra,
        VehicleHash.Felon
    };

    // Dealer principal
    public readonly Vector3 DealerPosition =
        new Vector3(-45.2f, -1098.5f, 26.4f);

    public void Initialize()
    {
        GenerateStock();

        World.CreateBlip(
            DealerPosition)
            .Sprite = BlipSprite.PersonalVehicleCar;
    }

    public void GenerateStock()
    {
        Vehicles.Clear();

        Vector3 start =
            DealerPosition + new Vector3(0, 8, 0);

        for (int i = 0; i < 6; i++)
        {
            DealerVehicle dv =
                new DealerVehicle();

            dv.Model =
                Pool[random.Next(Pool.Length)];

            dv.NewVehicle =
                random.NextDouble() > 0.5;

            dv.Mileage =
                dv.NewVehicle ?
                random.Next(0, 200) :
                random.Next(15000, 220000);

            int basePrice =
                random.Next(10000, 120000);

            basePrice =
                (basePrice / 1000) * 1000;

            dv.Price = basePrice;

            dv.Position =
                start + new Vector3(i * 4f, 0, 0);

            dv.Heading = 90f;

            Vehicles.Add(dv);
        }
    }

    public void Spawn()
    {
        foreach (DealerVehicle d in Vehicles)
        {
            if (d.SpawnedVehicle != null &&
                d.SpawnedVehicle.Exists())
                continue;

            d.SpawnedVehicle =
                World.CreateVehicle(
                    d.Model,
                    d.Position,
                    d.Heading);

            if (d.SpawnedVehicle == null)
                continue;

            d.SpawnedVehicle.IsPersistent = true;

            d.SpawnedVehicle.LockStatus =
                VehicleLockStatus.Unlocked;

            d.SpawnedVehicle.EngineRunning = false;

            d.SpawnedVehicle.IsEngineRunning = false;
        }
    }

    public void Update()
    {
        Spawn();

        Ped player =
            Game.Player.Character;

        if (player == null)
            return;

        foreach (DealerVehicle d in Vehicles)
        {
            if (d.SpawnedVehicle == null)
                continue;

            if (!d.SpawnedVehicle.Exists())
                continue;

            float dist =
                player.Position.DistanceTo(
                    d.SpawnedVehicle.Position);

            if (dist < 4f)
            {
                GTA.UI.Screen.ShowSubtitle(
                    "~g~$" + d.Price +
                    "\nMileage: " +
                    d.Mileage +
                    " km\nPress E to buy",
                    1);

                if (Game.IsKeyPressed(Keys.E))
                {
                    if (SaveManager.Data.Cash >= d.Price)
                    {
                        SaveManager.Data.Cash -= d.Price;

                        Notify.Success(
                            "Vehicle purchased.");

                        d.SpawnedVehicle.EngineRunning = true;
                    }
                    else
                    {
                        Notify.Error(
                            "Not enough money.");
                    }
                }
            }
        }
    }
}

public class PlayerData
{
    public double Cash = 5000;

    public double Bank = 15000;

    public float Hunger = 100f;

    public float Thirst = 100f;

    public float FuelPrice = 1.80f;

    public bool DriverLicense;

    public bool TruckLicense;

    public bool BikeLicense;

    public bool PilotLicense;

    public int DealerReputation;

    public int MafiaReputation;

    public int PoliceReputation;

    public string CurrentJob = "";
}


//## SaveManager fără Newtonsoft

//```csharp
public static class SaveManager
{
    public static PlayerData Data =
        new PlayerData();

    public static void Initialize()
    {
        if (!Directory.Exists(LSPaths.Folder))
            Directory.CreateDirectory(LSPaths.Folder);

        if (!File.Exists(LSPaths.SaveFile))
        {
            Save();
            return;
        }

        Load();
    }

    public static void Save()
    {
        List<string> lines =
            new List<string>();

        lines.Add("Cash=" + Data.Cash.ToString(CultureInfo.InvariantCulture));
        lines.Add("Bank=" + Data.Bank.ToString(CultureInfo.InvariantCulture));
        lines.Add("Hunger=" + Data.Hunger.ToString(CultureInfo.InvariantCulture));
        lines.Add("Thirst=" + Data.Thirst.ToString(CultureInfo.InvariantCulture));
        lines.Add("FuelPrice=" + Data.FuelPrice.ToString(CultureInfo.InvariantCulture));

        lines.Add("DriverLicense=" + Data.DriverLicense);
        lines.Add("TruckLicense=" + Data.TruckLicense);
        lines.Add("BikeLicense=" + Data.BikeLicense);
        lines.Add("PilotLicense=" + Data.PilotLicense);

        lines.Add("DealerRep=" + Data.DealerReputation);
        lines.Add("PoliceRep=" + Data.PoliceReputation);
        lines.Add("MafiaRep=" + Data.MafiaReputation);

        lines.Add("CurrentJob=" + Data.CurrentJob);

        File.WriteAllLines(
            LSPaths.SaveFile,
            lines.ToArray());
    }

    public static void Load()
    {
        foreach (string line in File.ReadAllLines(LSPaths.SaveFile))
        {
            string[] split =
                line.Split('=');

            if (split.Length != 2)
                continue;

            string key = split[0];
            string value = split[1];

            switch (key)
            {
                case "Cash":
                    double.TryParse(value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out Data.Cash);
                    break;

                case "Bank":
                    double.TryParse(value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out Data.Bank);
                    break;

                case "Hunger":
                    float.TryParse(value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out Data.Hunger);
                    break;

                case "Thirst":
                    float.TryParse(value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out Data.Thirst);
                    break;

                case "FuelPrice":
                    float.TryParse(value,
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out Data.FuelPrice);
                    break;

                case "DriverLicense":
                    bool.TryParse(value,
                        out Data.DriverLicense);
                    break;

                case "TruckLicense":
                    bool.TryParse(value,
                        out Data.TruckLicense);
                    break;

                case "BikeLicense":
                    bool.TryParse(value,
                        out Data.BikeLicense);
                    break;

                case "PilotLicense":
                    bool.TryParse(value,
                        out Data.PilotLicense);
                    break;

                case "DealerRep":
                    int.TryParse(value,
                        out Data.DealerReputation);
                    break;

                case "PoliceRep":
                    int.TryParse(value,
                        out Data.PoliceReputation);
                    break;

                case "MafiaRep":
                    int.TryParse(value,
                        out Data.MafiaReputation);
                    break;

                case "CurrentJob":
                    Data.CurrentJob = value;
                    break;
            }
        }
    }
}
