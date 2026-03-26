using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;


public static class SaveSystem
{
    public static void SavePlayer(Player player)
    {
        BinaryFormatter formatter = new BinaryFormatter();

        //path to save file
        string path = Application.persistentDataPath + "/player.xdd";
        FileStream stream = new FileStream(path, FileMode.Create);

        //instance of PlayerData
        PlayerData data = new PlayerData(player);

        //translates to binary
        formatter.Serialize(stream, data);
        stream.Close();

    }

    public static PlayerData LoadPlayer()
    {
        string path = Application.persistentDataPath + "/player.xdd";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            //translates from binary
            PlayerData data = formatter.Deserialize(stream) as PlayerData;
            stream.Close();

            return data;
        }
        else
        {
            //Debug.LogError("Save file not found in " + path);
            return null;
        }
    }


    public static void SaveSettings(SettingsMenu settings)
    {
        BinaryFormatter formatter = new BinaryFormatter();

        //path to save file
        string path = Application.persistentDataPath + "/settings.xdd";
        FileStream stream = new FileStream(path, FileMode.Create);

        //instance of PlayerData
        PlayerData data = new PlayerData(settings);

        //translates to binary
        formatter.Serialize(stream, data);
        stream.Close();

    }

    public static PlayerData LoadSettings()
    {
        string path = Application.persistentDataPath + "/settings.xdd";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            //translates from binary
            PlayerData data = formatter.Deserialize(stream) as PlayerData;
            stream.Close();

            return data;
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }


}
