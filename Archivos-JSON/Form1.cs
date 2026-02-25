using System;
using System.Data;
using System.IO;
// removed unused runtime serialization usings to remain compatible with .NET Framework 4.7.2 build
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Archivos_JSON
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCargarJSON_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
                openFileDialog1.Title = "Seleccionar archivo JSON";

                if (openFileDialog1.ShowDialog() != DialogResult.OK)
                    return;

                string path = openFileDialog1.FileName;
                string json = File.ReadAllText(path);

                DataTable table = JsonToDataTable(json);

                dgvJSON.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al procesar el archivo:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable JsonToDataTable(string json)
        {
            // Parser simple y tolerante para el formato esperado: arreglo de objetos planos
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException("JSON vacío.");

            int idx = 0;
            // buscar '['
            while (idx < json.Length && char.IsWhiteSpace(json[idx])) idx++;
            if (idx >= json.Length || json[idx] != '[')
                throw new InvalidDataException("El JSON debe comenzar con '[' y ser un arreglo de objetos.");

            // encontrar contenido entre [ ]
            int startArray = idx;
            int endArray = json.LastIndexOf(']');
            if (endArray <= startArray)
                throw new InvalidDataException("JSON inválido.");

            string inside = json.Substring(startArray + 1, endArray - startArray - 1);

            // separar objetos al nivel superior
            var objects = new System.Collections.Generic.List<string>();
            int depth = 0;
            int objStart = -1;
            for (int i = 0; i < inside.Length; i++)
            {
                char c = inside[i];
                if (c == '{')
                {
                    if (depth == 0) objStart = i;
                    depth++;
                }
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0 && objStart >= 0)
                    {
                        string objText = inside.Substring(objStart, i - objStart + 1);
                        objects.Add(objText);
                        objStart = -1;
                    }
                }
            }

            if (objects.Count == 0)
                throw new InvalidDataException("El JSON no contiene objetos.");

            var rows = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, string>>();
            var columns = new System.Collections.Generic.HashSet<string>();

            foreach (var obj in objects)
            {
                var dict = ParseObject(obj);
                rows.Add(dict);
                foreach (var k in dict.Keys) columns.Add(k);
            }

            DataTable table = new DataTable();
            foreach (var col in columns)
                table.Columns.Add(col, typeof(string));

            foreach (var dict in rows)
            {
                var row = table.NewRow();
                foreach (DataColumn c in table.Columns)
                    row[c.ColumnName] = DBNull.Value;

                foreach (var kv in dict)
                {
                    row[kv.Key] = kv.Value ?? string.Empty;
                }

                table.Rows.Add(row);
            }

            return table;
        }

        private System.Collections.Generic.Dictionary<string, string> ParseObject(string objText)
        {
            var dict = new System.Collections.Generic.Dictionary<string, string>();
            int i = 0;
            int n = objText.Length;
            // expect starting '{'
            while (i < n && char.IsWhiteSpace(objText[i])) i++;
            if (i < n && objText[i] == '{') i++; else throw new InvalidDataException("Objeto JSON inválido.");

            while (i < n)
            {
                // skip whitespace and commas
                while (i < n && (char.IsWhiteSpace(objText[i]) || objText[i] == ',')) i++;
                if (i >= n || objText[i] == '}') break;

                // parse key (string)
                if (objText[i] != '"') throw new InvalidDataException("Se esperaba una clave entre comillas.");
                string key = ParseJsonString(objText, ref i);

                // skip whitespace
                while (i < n && char.IsWhiteSpace(objText[i])) i++;
                if (i >= n || objText[i] != ':') throw new InvalidDataException("Se esperaba ':' después de la clave.");
                i++; // skip ':'

                // skip whitespace
                while (i < n && char.IsWhiteSpace(objText[i])) i++;
                if (i >= n) break;

                // parse value
                string value = null;
                if (objText[i] == '"')
                {
                    value = ParseJsonString(objText, ref i);
                }
                else if (objText[i] == '{')
                {
                    // capture object raw
                    int start = i;
                    int depth = 0;
                    while (i < n)
                    {
                        if (objText[i] == '{') depth++;
                        else if (objText[i] == '}') depth--;
                        i++;
                        if (depth == 0) break;
                    }
                    value = objText.Substring(start, i - start);
                }
                else if (objText[i] == '[')
                {
                    int start = i;
                    int depth = 0;
                    while (i < n)
                    {
                        if (objText[i] == '[') depth++;
                        else if (objText[i] == ']') depth--;
                        i++;
                        if (depth == 0) break;
                    }
                    value = objText.Substring(start, i - start);
                }
                else
                {
                    // number, true, false, null
                    int start = i;
                    while (i < n && objText[i] != ',' && objText[i] != '}') i++;
                    value = objText.Substring(start, i - start).Trim();
                }

                dict[key] = value;
            }

            return dict;
        }

        private string ParseJsonString(string s, ref int i)
        {
            // s[i] must be '"'
            if (s[i] != '"') throw new InvalidDataException("Se esperaba cadena entre comillas.");
            i++; // skip '"'
            var sb = new System.Text.StringBuilder();
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') break;
                if (c == '\\')
                {
                    if (i >= s.Length) break;
                    char esc = s[i++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            // unicode
                            if (i + 4 <= s.Length)
                            {
                                string hex = s.Substring(i, 4);
                                if (int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out int code))
                                {
                                    sb.Append((char)code);
                                    i += 4;
                                }
                            }
                            break;
                        default:
                            sb.Append(esc);
                            break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }
    }
}
