using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Progetto_Naso
{
    public partial class AggiungiMacchina : Form
    {
        // Stringa di connessione al database
        public string cS = "Data Source=10.50.32.116;Initial Catalog = 2iot-VFA;Persist Security Info=True;User ID = vfa; Password=vfa;Encrypt=False";

        // Classi di supporto per la gestione degli oggetti nelle ComboBox e CheckedListBox
        public class Proprietari
        {
            public int Id;
            public string Nome;
            public string Cognome;
            public override string ToString() => Nome + " " + Cognome;
        }

        public class SensoreInfo
        {
            public int Id;
            public string NomeSensore;
            public override string ToString() => NomeSensore;
        }

        List<Proprietari> ListProp = new List<Proprietari>();
        List<SensoreInfo> ListSens = new List<SensoreInfo>();

        public AggiungiMacchina()
        {
            InitializeComponent();
            // Colleghiamo l'evento di selezione della griglia
            MacchineVisual.SelectionChanged += MacchineVisual_SelectionChanged;
        }

        private void AggiungiMacchina_Load(object sender, EventArgs e)
        {
            CaricaDatiIniziali();
            CaricaGriglia();
        }

        private void CaricaDatiIniziali()
        {
            try
            {
                using (var conn = new SqlConnection(cS))
                {
                    conn.Open();

                    // Caricamento Proprietari
                    string queryProp = "SELECT Id, Nome, Cognome FROM Proprietario";
                    using (var cmdProp = new SqlCommand(queryProp, conn))
                    {
                        using (var reader = cmdProp.ExecuteReader())
                        {
                            ListProp.Clear();
                            while (reader.Read())
                            {
                                ListProp.Add(new Proprietari { Id = reader.GetInt32(0), Nome = reader.GetString(1), Cognome = reader.GetString(2) });
                            }
                        }
                    }

                    // Caricamento Sensori
                    string querySens = "SELECT Id_Sensore, Sensori FROM Sensore";
                    using (var cmdSens = new SqlCommand(querySens, conn))
                    {
                        using (var reader = cmdSens.ExecuteReader())
                        {
                            ListSens.Clear();
                            while (reader.Read())
                            {
                                ListSens.Add(new SensoreInfo { Id = reader.GetInt32(0), NomeSensore = reader.GetString(1) });
                            }
                        }
                    }
                }

                comboBox1.Items.Clear();
                comboBox1.Items.Add("NESSUN PROPRIETARIO");
                foreach (var p in ListProp) comboBox1.Items.Add(p);
                comboBox1.SelectedIndex = 0;

                checkedListBox1.Items.Clear();
                foreach (var s in ListSens) checkedListBox1.Items.Add(s);
            }
            catch (Exception ex) { MessageBox.Show("Errore inizializzazione: " + ex.Message); }
        }

        private void CaricaGriglia()
        {
            try
            {
                using (var conn = new SqlConnection(cS))
                {
                    conn.Open();
                    string queryGrid = @"
                        SELECT Macchina.Id, 
                               Macchina.Nome AS [Nome Macchina], 
                               Macchina.note AS [Note], 
                               Macchina.Data_Creazione AS [Creato il], 
                               Proprietario.Nome + ' ' + Proprietario.Cognome AS [Proprietario]
                        FROM Macchina 
                        LEFT JOIN AbbMacchinaProp ON Macchina.Id = AbbMacchinaProp.IdMacchina 
                        LEFT JOIN Proprietario ON Proprietario.Id = AbbMacchinaProp.Id_Proprietario";

                    using (var cmdGrid = new SqlCommand(queryGrid, conn))
                    {
                        DataTable dt = new DataTable();
                        dt.Load(cmdGrid.ExecuteReader());
                        MacchineVisual.DataSource = dt;

                        if (MacchineVisual.Columns.Contains("Id"))
                            MacchineVisual.Columns["Id"].Visible = false;

                        MacchineVisual.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Errore griglia: " + ex.Message); }
        }

        // --- NUOVA LOGICA: CLICK SULLA RIGA ---
        private void MacchineVisual_SelectionChanged(object sender, EventArgs e)
        {
            if (MacchineVisual.CurrentRow == null || MacchineVisual.CurrentRow.Index < 0) return;

            try
            {
                var row = MacchineVisual.CurrentRow;
                int idMacchina = Convert.ToInt32(row.Cells["Id"].Value);

                // Popolamento TextBox (Assumo textBox1 = Nome, textBox2 = Note come da immagine)
                textBox1.Text = row.Cells["Nome Macchina"].Value?.ToString();
                textBox2.Text = row.Cells["Note"].Value?.ToString();

                // Popolamento ComboBox Proprietario
                string nomePropGriglia = row.Cells["Proprietario"].Value?.ToString();
                bool trovato = false;
                for (int i = 0; i < comboBox1.Items.Count; i++)
                {
                    if (comboBox1.Items[i].ToString() == nomePropGriglia)
                    {
                        comboBox1.SelectedIndex = i;
                        trovato = true;
                        break;
                    }
                }
                if (!trovato) comboBox1.SelectedIndex = 0;

                // Popolamento CheckedListBox Sensori dal Database
                AggiornaSensoriCheckati(idMacchina);
            }
            catch { /* Gestione silenziosa per evitare crash durante il refresh della griglia */ }
        }

        private void AggiornaSensoriCheckati(int idMacchina)
        {
            // Reset dei check correnti
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);

            try
            {
                using (var conn = new SqlConnection(cS))
                {
                    conn.Open();
                    string query = "SELECT IdSensore FROM AbbSensMacchina WHERE IdMacchina = @id";
                    List<int> idsSensori = new List<int>();

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idMacchina);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read()) idsSensori.Add(reader.GetInt32(0));
                        }
                    }

                    // Spunta i sensori corrispondenti
                    for (int i = 0; i < checkedListBox1.Items.Count; i++)
                    {
                        var sensore = (SensoreInfo)checkedListBox1.Items[i];
                        if (idsSensori.Contains(sensore.Id))
                        {
                            checkedListBox1.SetItemChecked(i, true);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Errore sensori: " + ex.Message); }
        }

        private void AGGIUNGI_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Inserire un nome per la macchina.");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cS))
                {
                    conn.Open();
                    string queryInsMac = "INSERT INTO Macchina (Nome, note, Data_Creazione) OUTPUT INSERTED.Id VALUES (@n, @note, @d)";
                    int newId;
                    using (var cmd = new SqlCommand(queryInsMac, conn))
                    {
                        cmd.Parameters.AddWithValue("@n", textBox1.Text);
                        cmd.Parameters.AddWithValue("@note", textBox2.Text); // Usiamo textBox2 per le note
                        cmd.Parameters.AddWithValue("@d", DateTime.Now);
                        newId = (int)cmd.ExecuteScalar();
                    }

                    if (comboBox1.SelectedIndex > 0)
                    {
                        var p = (Proprietari)comboBox1.SelectedItem;
                        string queryAbbP = "INSERT INTO AbbMacchinaProp (IdMacchina, Id_Proprietario, Data_Abb) VALUES (@m, @p, @d)";
                        using (var cmd = new SqlCommand(queryAbbP, conn))
                        {
                            cmd.Parameters.AddWithValue("@m", newId);
                            cmd.Parameters.AddWithValue("@p", p.Id);
                            cmd.Parameters.AddWithValue("@d", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    foreach (SensoreInfo s in checkedListBox1.CheckedItems)
                    {
                        string queryAbbS = "INSERT INTO AbbSensMacchina (IdMacchina, IdSensore, Data_Abb) VALUES (@m, @s, @d)";
                        using (var cmd = new SqlCommand(queryAbbS, conn))
                        {
                            cmd.Parameters.AddWithValue("@m", newId);
                            cmd.Parameters.AddWithValue("@s", s.Id);
                            cmd.Parameters.AddWithValue("@d", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                CaricaGriglia();
                MessageBox.Show("Macchina aggiunta correttamente!");
            }
            catch (Exception ex) { MessageBox.Show("Errore inserimento: " + ex.Message); }
        }

        private void CANCELLA_Click(object sender, EventArgs e)
        {
            if (MacchineVisual.CurrentRow == null) return;

            try
            {
                int idMacchina = Convert.ToInt32(MacchineVisual.CurrentRow.Cells["Id"].Value);
                if (MessageBox.Show("Eliminare la macchina e i dati correlati?", "Conferma", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (var conn = new SqlConnection(cS))
                    {
                        conn.Open();
                        using (var trans = conn.BeginTransaction())
                        {
                            try
                            {
                                new SqlCommand($"DELETE FROM AbbSensMacchina WHERE IdMacchina = {idMacchina}", conn, trans).ExecuteNonQuery();
                                new SqlCommand($"DELETE FROM AbbMacchinaProp WHERE IdMacchina = {idMacchina}", conn, trans).ExecuteNonQuery();
                                new SqlCommand($"DELETE FROM Dati WHERE IdMacchina = {idMacchina}", conn, trans).ExecuteNonQuery();
                                new SqlCommand($"DELETE FROM Macchina WHERE Id = {idMacchina}", conn, trans).ExecuteNonQuery();
                                trans.Commit();
                            }
                            catch { trans.Rollback(); throw; }
                        }
                    }
                    CaricaGriglia();
                    MessageBox.Show("Eliminato con successo.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Errore: " + ex.Message); }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void aggiorna_Click(object sender, EventArgs e)
        {
            // 1. Verifichiamo che ci sia effettivamente una riga selezionata da aggiornare
            if (MacchineVisual.CurrentRow == null || MacchineVisual.CurrentRow.Index < 0)
            {
                MessageBox.Show("Seleziona prima una macchina dalla griglia per poterla aggiornare.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Il campo Nome non può essere vuoto.");
                return;
            }

            // Recuperiamo l'ID della macchina che stiamo modificando
            int idMacchina = Convert.ToInt32(MacchineVisual.CurrentRow.Cells["Id"].Value);

            try
            {
                using (var conn = new SqlConnection(cS))
                {
                    conn.Open();

                    // Iniziamo una transazione: o si aggiorna tutto o niente
                    using (var trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // FASE 1: Aggiornamento dati di base (Nome e Note)
                            string queryUpdMac = "UPDATE Macchina SET Nome = @n, note = @note WHERE Id = @id";
                            using (var cmd = new SqlCommand(queryUpdMac, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@n", textBox1.Text);
                                cmd.Parameters.AddWithValue("@note", textBox2.Text);
                                cmd.Parameters.AddWithValue("@id", idMacchina);
                                cmd.ExecuteNonQuery();
                            }

                            // FASE 2: Aggiornamento Proprietario
                            // Cancelliamo il vecchio abbinamento (se esisteva)
                            string queryDelProp = "DELETE FROM AbbMacchinaProp WHERE IdMacchina = @id";
                            using (var cmd = new SqlCommand(queryDelProp, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", idMacchina);
                                cmd.ExecuteNonQuery();
                            }

                            // Inseriamo il nuovo abbinamento (solo se non è su "NESSUN PROPRIETARIO")
                            if (comboBox1.SelectedIndex > 0)
                            {
                                var p = (Proprietari)comboBox1.SelectedItem;
                                string queryInsProp = "INSERT INTO AbbMacchinaProp (IdMacchina, Id_Proprietario, Data_Abb) VALUES (@m, @p, @d)";
                                using (var cmd = new SqlCommand(queryInsProp, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@m", idMacchina);
                                    cmd.Parameters.AddWithValue("@p", p.Id);
                                    cmd.Parameters.AddWithValue("@d", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // FASE 3: Aggiornamento Sensori
                            // Cancelliamo i vecchi abbinamenti
                            string queryDelSens = "DELETE FROM AbbSensMacchina WHERE IdMacchina = @id";
                            using (var cmd = new SqlCommand(queryDelSens, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", idMacchina);
                                cmd.ExecuteNonQuery();
                            }

                            // Inseriamo i nuovi abbinamenti spuntati
                            foreach (SensoreInfo s in checkedListBox1.CheckedItems)
                            {
                                string queryInsSens = "INSERT INTO AbbSensMacchina (IdMacchina, IdSensore, Data_Abb) VALUES (@m, @s, @d)";
                                using (var cmd = new SqlCommand(queryInsSens, conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@m", idMacchina);
                                    cmd.Parameters.AddWithValue("@s", s.Id);
                                    cmd.Parameters.AddWithValue("@d", DateTime.Now);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Se arriviamo qui, è andato tutto bene: confermiamo sul database!
                            trans.Commit();
                        }
                        catch (Exception ex)
                        {
                            // C'è stato un errore! Annulliamo tutte le modifiche fatte finora
                            trans.Rollback();
                            throw new Exception("Transazione annullata per errore: " + ex.Message);
                        }
                    }
                }

                // FASE 4: Aggiorniamo la griglia visiva e avvisiamo l'utente
                CaricaGriglia();
                MessageBox.Show("Dati aggiornati correttamente!", "Aggiornamento completato", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Si è verificato un errore: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}