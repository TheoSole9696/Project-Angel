using System;
using System.IO;
using System.Text.Json;

class SistemSave
{
    //aqui é onde a mecanica de save são armazenadas
    static string pastaSaves = "Saves";
    static string CaminhoSlot(in int slot)
    {
        return Path.Combine(pastaSaves, $"slot{slot}.json");
    }
    public static bool ExisteSave(int slot)
    {
        return File.Exists(CaminhoSlot(slot));
    }
    public static void Salvar(int slot, EstadoJogo estado)
    {
        Directory.CreateDirectory(pastaSaves);
        string json = JsonSerializer.Serialize(estado, new JsonSerializerOptions
        {
            IncludeFields = true,
            WriteIndented = true
        });
        File.WriteAllText(CaminhoSlot(slot), json);
    }
    public static EstadoJogo Carregar(int slot)
    {
        string json = File.ReadAllText(CaminhoSlot(slot));
        return JsonSerializer.Deserialize<EstadoJogo>(json, new JsonSerializerOptions
        {
            IncludeFields = true
        }) ?? throw new InvalidDataException("O arquivo de save está vazio ou contém dados inválidos.");
    }
    public static void Apagar(int slot)
    {
        if (ExisteSave(slot))
        {
            File.Delete(CaminhoSlot(slot));
        }
    }
}