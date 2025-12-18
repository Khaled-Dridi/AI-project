using System;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Reads a .cellreplay file and exports full per-frame, per-cell data
/// (including transforms, stats and AI outputs) to JSON and CSV.
/// This is meant to be called after recording has finished.
/// </summary>
public static class ReplayExporter
{
    private const string FileMagic = "CELL_REPLAY_V2";

    public static void ExportFullReplayToJsonAndCsv(string replayFilePath, string outputFolder)
    {
        if (string.IsNullOrEmpty(replayFilePath) || !File.Exists(replayFilePath))
        {
            Debug.LogError($"[ReplayExporter] Replay file not found: {replayFilePath}");
            return;
        }

        if (string.IsNullOrEmpty(outputFolder))
        {
            Debug.LogError("[ReplayExporter] Output folder is null or empty.");
            return;
        }

        try
        {
            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[ReplayExporter] Failed to create output folder '{outputFolder}': {ex.Message}");
            return;
        }

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string baseName = Path.GetFileNameWithoutExtension(replayFilePath) + "_frames_" + timestamp;

        string jsonPath = Path.Combine(outputFolder, baseName + ".json");
        string csvPath = Path.Combine(outputFolder, baseName + ".csv");

        using (var fs = new FileStream(replayFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        using (var reader = new BinaryReader(fs))
        using (var jsonWriter = new StreamWriter(jsonPath, false, Encoding.UTF8))
        using (var csvWriter = new StreamWriter(csvPath, false, Encoding.UTF8))
        {
            // Read and validate header
            string magic = reader.ReadString();
            if (magic != FileMagic)
            {
                Debug.LogError($"[ReplayExporter] Unsupported replay format: {magic}");
                return;
            }

            float deltaTime = reader.ReadSingle();

            // CSV header: one row per (frame, cell)
            csvWriter.WriteLine("Frame,Time,CellId,Type,PosX,PosY,RotZ,Stamina,Health,Split,Digest,IsDigesting,AiRotation,AiSpeed,ActiveRays");

            // JSON: write top-level array and stream entries
            jsonWriter.WriteLine("[");
            bool firstJson = true;

            while (fs.Position < fs.Length)
            {
                int frameIndex;
                int cellCount;

                try
                {
                    frameIndex = reader.ReadInt32();
                    cellCount = reader.ReadInt32();
                }
                catch (EndOfStreamException)
                {
                    break;
                }

                float time = frameIndex * deltaTime;

                for (int i = 0; i < cellCount; i++)
                {
                    int id = reader.ReadInt32();
                    byte typeByte = reader.ReadByte();

                    float posX = reader.ReadSingle();
                    float posY = reader.ReadSingle();
                    float rotZ = reader.ReadSingle();

                    float stamina = reader.ReadSingle();
                    float health = reader.ReadSingle();
                    float split = reader.ReadSingle();

                    float digest = reader.ReadSingle();
                    bool isDigesting = reader.ReadBoolean();

                    float aiRotation = reader.ReadSingle();
                    float aiSpeed = reader.ReadSingle();
                    int activeRays = reader.ReadInt32();

                    string type = typeByte == 1 ? "Hunter" : "Prey";

                    // CSV row
                    csvWriter.WriteLine(string.Join(",",
                        frameIndex,
                        time.ToString("F6"),
                        id,
                        type,
                        posX.ToString("F6"),
                        posY.ToString("F6"),
                        rotZ.ToString("F6"),
                        stamina.ToString("F6"),
                        health.ToString("F6"),
                        split.ToString("F6"),
                        digest.ToString("F6"),
                        isDigesting ? "1" : "0",
                        aiRotation.ToString("F6"),
                        aiSpeed.ToString("F6"),
                        activeRays
                    ));

                    // JSON object
                    if (!firstJson)
                    {
                        jsonWriter.WriteLine(",");
                    }
                    firstJson = false;

                    jsonWriter.Write("  {");
                    jsonWriter.Write("\"frame\":" + frameIndex + ",");
                    jsonWriter.Write("\"time\":" + time.ToString("F6") + ",");
                    jsonWriter.Write("\"cellId\":" + id + ",");
                    jsonWriter.Write("\"type\":\"" + type + "\",");
                    jsonWriter.Write("\"posX\":" + posX.ToString("F6") + ",");
                    jsonWriter.Write("\"posY\":" + posY.ToString("F6") + ",");
                    jsonWriter.Write("\"rotZ\":" + rotZ.ToString("F6") + ",");
                    jsonWriter.Write("\"stamina\":" + stamina.ToString("F6") + ",");
                    jsonWriter.Write("\"health\":" + health.ToString("F6") + ",");
                    jsonWriter.Write("\"split\":" + split.ToString("F6") + ",");
                    jsonWriter.Write("\"digest\":" + digest.ToString("F6") + ",");
                    jsonWriter.Write("\"isDigesting\":" + (isDigesting ? "true" : "false") + ",");
                    jsonWriter.Write("\"aiRotation\":" + aiRotation.ToString("F6") + ",");
                    jsonWriter.Write("\"aiSpeed\":" + aiSpeed.ToString("F6") + ",");
                    jsonWriter.Write("\"activeRays\":" + activeRays);
                    jsonWriter.Write("}");
                }

                csvWriter.Flush();
                jsonWriter.Flush();
            }

            jsonWriter.WriteLine();
            jsonWriter.WriteLine("]");
        }

        Debug.Log($"[ReplayExporter] Exported full replay frames to JSON and CSV in: {outputFolder}");
    }
}
