using System;
using System.Data;
using System.IO;
using Newtonsoft.Json;

public class GestorDatos
{
    // Cargar XML
    public DataTable CargarXML(string rutaArchivo)
    {
        DataTable dt = new DataTable();
        try
        {
            dt.ReadXml(rutaArchivo);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al leer XML: {ex.Message}");
        }
        return dt;
    }

    // Cargar JSON
    public DataTable CargarJSON(string rutaArchivo)
    {
        DataTable dt = new DataTable();
        try
        {
            string jsonContent = File.ReadAllText(rutaArchivo);
            dt = JsonConvert.DeserializeObject<DataTable>(jsonContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al leer JSON: {ex.Message}");
        }
        return dt;
    }

    // Cargar CSV y TXT (Archivos delimitados)
    public DataTable CargarDelimitado(string rutaArchivo, char delimitador)
    {
        DataTable dt = new DataTable();
        try
        {
            string[] lineas = File.ReadAllLines(rutaArchivo);
            if (lineas.Length > 0)
            {
                // Crear columnas basadas en la primera línea (encabezados)
                string[] encabezados = lineas[0].Split(delimitador);
                foreach (string encabezado in encabezados)
                {
                    dt.Columns.Add(encabezado.Trim());
                }

                // Llenar datos
                for (int i = 1; i < lineas.Length; i++)
                {
                    string[] datos = lineas[i].Split(delimitador);
                    dt.Rows.Add(datos);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al leer archivo delimitado: {ex.Message}");
        }
        return dt;
    }

    // Unir los 4 DataTables en uno solo
    public DataTable CombinarDataTables(DataTable json, DataTable xml, DataTable txt, DataTable csv)
    {
        // Se clona la estructura del primer DataTable (asumiendo que todos tienen las mismas columnas)
        DataTable dtCombinado = json.Clone();

        // Se fusionan los datos
        if (json != null) dtCombinado.Merge(json);
        if (xml != null) dtCombinado.Merge(xml);
        if (txt != null) dtCombinado.Merge(txt);
        if (csv != null) dtCombinado.Merge(csv);

        return dtCombinado;
    }

    // --- MÉTODOS CRUD ---

    // Agregar registro
    public void AgregarRegistro(DataTable dt, object[] valores)
    {
        if (dt != null)
        {
            dt.Rows.Add(valores);
            dt.AcceptChanges();
        }
    }

    // Modificar registro
    public void ModificarRegistro(DataTable dt, int indiceFila, string nombreColumna, object nuevoValor)
    {
        if (dt != null && indiceFila >= 0 && indiceFila < dt.Rows.Count)
        {
            dt.Rows[indiceFila][nombreColumna] = nuevoValor;
            dt.AcceptChanges();
        }
    }

    // Eliminar registro
    public void EliminarRegistro(DataTable dt, int indiceFila)
    {
        if (dt != null && indiceFila >= 0 && indiceFila < dt.Rows.Count)
        {
            dt.Rows[indiceFila].Delete();
            dt.AcceptChanges();
        }
    }


}
