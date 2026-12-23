
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SavePlayerData()
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/player.save";
        FileStream stream = new FileStream(path, FileMode.Create);

        PlayerData data = new PlayerData();

        
        formatter.Serialize(stream, data);
        stream.Close();
    }


    public static PlayerData LoadPlayerData()
    {
        string path = Application.persistentDataPath + "/player.save";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream stream = new FileStream(path, FileMode.Open))
            {
                //formatter.Deserialize(stream);
                return formatter.Deserialize(stream) as PlayerData;
            }

           
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }
}
