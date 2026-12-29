using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace TrekkyInterpreter
{
    public class MainForm : Form
    {
        private Label _lblFile;
        private Label _lblSynth;
        private Label _lblKpis;
        private RichTextBox _rtbOutput;
        private Button _btnLoad;
        private Button _btnPasteCode;
        private Button _btnExport;
        private ComboBox _cmbExamples;
        private string _lastExportText = "";

        public MainForm()
        {
            Text = "Trekky Mountain 2027 — Intérprete Psicolaboral (.exe)";
            Size = new Size(1020, 740);
            MinimumSize = new Size(780, 520);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 14, 34);     // #120e22
            ForeColor = Color.FromArgb(243, 238, 252);  // #f3eefc
            Font = new Font("Segoe UI", 9.5f);

            // Top bar
            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(26, 20, 51), // #1a1433
                Padding = new Padding(12)
            };

            _btnLoad = new Button
            {
                Text = "Cargar JSON...",
                Width = 128,
                Height = 36,
                Location = new Point(12, 14),
                BackColor = Color.FromArgb(34, 28, 61),
                ForeColor = Color.FromArgb(243, 238, 252),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnLoad.FlatAppearance.BorderColor = Color.FromArgb(63, 208, 201);
            _btnLoad.Click += OnLoadJsonClick;

            _btnPasteCode = new Button
            {
                Text = "Pegar TM26-...",
                Width = 128,
                Height = 36,
                Location = new Point(148, 14),
                BackColor = Color.FromArgb(255, 181, 71), // #ffb547
                ForeColor = Color.FromArgb(18, 14, 34),
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnPasteCode.FlatAppearance.BorderColor = Color.FromArgb(255, 181, 71);
            _btnPasteCode.Click += OnPasteCodeClick;

            _cmbExamples = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 220,
                Location = new Point(286, 20),
                BackColor = Color.FromArgb(34, 28, 61),
                ForeColor = Color.White
            };
            _cmbExamples.Items.Add("Cargar ejemplo interno...");
            _cmbExamples.Items.Add("solid_fit (Ajuste Sólido)");
            _cmbExamples.Items.Add("moderate_fit (Ajuste Moderado)");
            _cmbExamples.Items.Add("limited_hierarchical (Bloqueo BARS)");
            _cmbExamples.Items.Add("deepening_erratic (Con Validaciones)");
            _cmbExamples.Items.Add("ties_and_shift (Empates)");
            _cmbExamples.SelectedIndex = 0;
            _cmbExamples.SelectedIndexChanged += OnExampleSelected;

            _btnExport = new Button
            {
                Text = "Exportar (.md/.txt)",
                Width = 148,
                Height = 36,
                Location = new Point(516, 14),
                BackColor = Color.FromArgb(58, 49, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Cursor = Cursors.Hand
            };
            _btnExport.FlatAppearance.BorderColor = Color.FromArgb(230, 114, 210);
            _btnExport.Click += OnExportClick;

            _lblFile = new Label
            {
                Text = "Ningún archivo cargado.",
                AutoSize = false,
                Width = 310,
                Height = 36,
                Location = new Point(676, 14),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(170, 161, 204),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            topPanel.Controls.Add(_btnLoad);
            topPanel.Controls.Add(_btnPasteCode);
            topPanel.Controls.Add(_cmbExamples);
            topPanel.Controls.Add(_btnExport);
            topPanel.Controls.Add(_lblFile);

            // Banner summary
            Panel bannerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(12, 24, 56),
                Padding = new Padding(14, 8, 14, 8)
            };

            _lblSynth = new Label
            {
                Text = "Carga un archivo JSON exportado desde TrekkyWeb o TrekkyCore para ver la interpretación psicolaboral detallada.",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(103, 232, 249)
            };

            _lblKpis = new Label
            {
                Text = "Admite: trekky_report_*.json (completo con todas las competencias y respuestas) y *_resumen.json.",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(180, 210, 235),
                Font = new Font("Segoe UI", 9.5f)
            };

            bannerPanel.Controls.Add(_lblKpis);
            bannerPanel.Controls.Add(_lblSynth);

            // Main report text area
            _rtbOutput = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(7, 13, 30),
                ForeColor = Color.FromArgb(228, 240, 252),
                Font = new Font("Segoe UI", 10.2f),
                Padding = new Padding(14)
            };

            Controls.Add(_rtbOutput);
            Controls.Add(bannerPanel);
            Controls.Add(topPanel);

            WriteWelcome();
        }

        private void WriteWelcome()
        {
            _rtbOutput.Clear();
            AppendHeading("Bienvenido al Intérprete Psicolaboral de Trekky Mountain");
            AppendBody(
                "Esta herramienta traduce los resultados numéricos generados por el juego (TrekkyWeb o TrekkyCore) " +
                "a un informe descriptivo claro y listo para lectura profesional por un psicólogo laboral.\r\n\r\n" +
                "Cómo usarla:\r\n" +
                "  1. En TrekkyWeb (navegador), presiona 'GENERAR INFORME' → 'Descargar JSON'.\r\n" +
                "  2. Aquí presiona 'Cargar Informe JSON...' y selecciona ese archivo.\r\n" +
                "  3. También puedes elegir cualquiera de los 5 casos de ejemplo en el menú desplegable de arriba.\r\n" +
                "  4. Presiona 'Exportar Interpretación' para guardar el informe completo en .md o .txt.");
        }

        private void OnPasteCodeClick(object sender, EventArgs e)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = "Pegar código de resultados TM26-...";
                dlg.Size = new Size(560, 260);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = Color.FromArgb(26, 20, 51);
                dlg.ForeColor = Color.FromArgb(243, 238, 252);

                Label lbl = new Label { Text = "Pega el código que empieza con TM26- (puedes pegar el correo completo):", Dock = DockStyle.Top, Height = 28, Padding = new Padding(10, 8, 10, 0) };
                TextBox txt = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = Color.FromArgb(12, 9, 24), ForeColor = Color.FromArgb(63, 208, 201), Font = new Font("Consolas", 9.2f) };
                Button ok = new Button { Text = "Decodificar e interpretar", Dock = DockStyle.Bottom, Height = 38, BackColor = Color.FromArgb(255, 181, 71), ForeColor = Color.FromArgb(18, 14, 34), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
                ok.Click += (s, ev) => { dlg.DialogResult = DialogResult.OK; dlg.Close(); };

                dlg.Controls.Add(txt);
                dlg.Controls.Add(lbl);
                dlg.Controls.Add(ok);

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string raw = txt.Text ?? "";
                    int idx = raw.IndexOf("TM26-", StringComparison.Ordinal);
                    if (idx < 0)
                    {
                        MessageBox.Show("No se encontró ningún código que empiece por 'TM26-'.", "Código inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    string token = raw.Substring(idx + 5).Trim();
                    int ws = token.IndexOfAny(new char[] { ' ', '\r', '\n', '\t' });
                    if (ws > 0) token = token.Substring(0, ws);
                    try
                    {
                        byte[] bytes = Convert.FromBase64String(token);
                        string json = Encoding.UTF8.GetString(bytes);
                        InterpretJson(json, "Código TM26 decodificado");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo decodificar el código TM26:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void OnLoadJsonClick(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar informe JSON de Trekky Mountain";
                ofd.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
                string defaultDir = @"D:\Treeky Mountain\TrekkyCore\reports";
                if (Directory.Exists(defaultDir))
                    ofd.InitialDirectory = defaultDir;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string raw = File.ReadAllText(ofd.FileName, Encoding.UTF8);
                        InterpretJson(raw, Path.GetFileName(ofd.FileName));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al leer el archivo:\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void OnExampleSelected(object sender, EventArgs e)
        {
            if (_cmbExamples.SelectedIndex <= 0) return;
            string selected = _cmbExamples.SelectedItem.ToString().Split(' ')[0];
            string path = Path.Combine(@"D:\Treeky Mountain\TrekkyCore\reports", selected + "_resumen.json");
            if (File.Exists(path))
            {
                string raw = File.ReadAllText(path, Encoding.UTF8);
                InterpretJson(raw, Path.GetFileName(path));
            }
            else
            {
                MessageBox.Show("No se encontró el archivo de ejemplo en:\r\n" + path + "\r\nEjecuta primero build_and_run.ps1 para generarlo.",
                    "Archivo no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OnExportClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_lastExportText)) return;
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Exportar interpretación psicolaboral";
                sfd.Filter = "Markdown (*.md)|*.md|Texto plano (*.txt)|*.txt";
                sfd.FileName = "interpretacion_psicolaboral_trekky.md";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, _lastExportText, Encoding.UTF8);
                    MessageBox.Show("Interpretación exportada correctamente.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void InterpretJson(string jsonText, string fileName)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();
            Dictionary<string, object> root = js.Deserialize<Dictionary<string, object>>(jsonText);

            // Detectar si viene envuelto en { report: ..., rawAnswers: ... } (TrekkyWeb) o plano (TrekkyCore resumen)
            Dictionary<string, object> rep = root.ContainsKey("report")
                ? AsDict(root["report"])
                : root;
            Dictionary<string, object> rawAns = root.ContainsKey("rawAnswers")
                ? AsDict(root["rawAnswers"])
                : null;

            string synth = GetString(rep, "adjustmentSynthesis", GetString(rep, "finalAdjustment", "N/D"));
            double finalIdx = GetDouble(rep, "finalIntegrationScore", GetDouble(rep, "finalIdx", 0));
            bool deepening = GetBool(rep, "requiresDeepening", GetBool(rep, "deepening", false));
            string mode = GetString(rep, "scoringMode", GetString(rep, "mode", "ManualSept2026"));
            string candidate = GetString(rep, "candidateName", "Evaluado");
            string tplName = GetString(rep, "template", "Perfil del cargo");

            Dictionary<string, object> btsa = AsDict(GetObj(rep, "btsa"));
            Dictionary<string, object> disc = AsDict(GetObj(rep, "disc"));
            Dictionary<string, object> bars = AsDict(GetObj(rep, "bars"));

            string btsaPrimary = NormalizeBtsa(GetString(btsa, "primary", "FI"));
            double btsaIcr = GetDouble(btsa, "icr", 0);
            double btsaDelta = GetDouble(btsa, "thinkingDelta", 0);
            string btsaCompat = GetString(btsa, "compat", GetString(btsa, "compatibility", "N/D"));
            bool btsaTie = IsTie(btsa);

            string discPrimary = GetString(disc, "primary", "D");
            double discConc = GetDouble(disc, "idDisc", GetDouble(disc, "concentration", 0));
            double discDelta = GetDouble(disc, "dAdap", GetDouble(disc, "adaptationDelta", 0));
            string discCompat = GetString(disc, "compat", GetString(disc, "compatibility", "N/D"));
            bool discTie = IsTie(disc);

            string barsCompat = GetString(bars, "compat", GetString(bars, "compatibility", "N/D"));
            double barsCov = GetDouble(bars, "coverage", 0);

            int completed = (int)GetDouble(rep, "completedEvents", 0);
            int totalActive = (int)GetDouble(rep, "totalActive", 0);

            _lblFile.Text = "Archivo: " + fileName;
            _lblSynth.Text = string.Format("Síntesis: {0}  |  Índice global: {1:F2}", synth, finalIdx);
            _lblKpis.Text = string.Format("Modo: {0}  ·  BTSA: {1} ({2})  ·  DISC: {3} ({4})  ·  BARS: {5} ({6:P1})",
                mode, btsaPrimary, TranslateCompat(btsaCompat), discPrimary, TranslateCompat(discCompat),
                TranslateBarsCompat(barsCompat), barsCov);

            _rtbOutput.Clear();
            StringBuilder md = new StringBuilder();

            Action<string> H = s => { AppendHeading(s); md.AppendLine("\r\n## " + s); };
            Action<string> P = s => { AppendBody(s + "\r\n"); md.AppendLine(s + "\r\n"); };
            Action<string> B = s => { AppendBody("  • " + s); md.AppendLine("- " + s); };

            AppendHeading("INFORME INTERPRETATIVO PSICOLABORAL — TREKKY MOUNTAIN");
            md.AppendLine("# INFORME INTERPRETATIVO PSICOLABORAL — TREKKY MOUNTAIN");
            P(string.Format("Archivo analizado: {0}\r\nCandidato / Caso: {1}\r\nCargo / Template: {2}\r\nModo de cálculo: {3}{4}",
                fileName, candidate, tplName, mode,
                totalActive > 0 ? string.Format("\r\nCobertura del juego: {0} / {1} eventos completados", completed, totalActive) : ""));

            H("1. Síntesis Ejecutiva y Alcance");
            P(string.Format("El resultado global corresponde a {0} (índice ponderado: {1:F2} sobre 1,00; pesos: 25% BTSA, 25% DISC y 50% Competencias BARS).", synth, finalIdx));
            P("Criterio profesional: esta categoría expresa correspondencia con los requerimientos definidos para el cargo, NO una decisión automática de contratación. Debe integrarse con entrevista por competencias y antecedentes laborales.");
            if (deepening)
                B("ATENCIÓN — Profundización sugerida: existen competencias con alta variabilidad conductual entre eventos. Se recomienda explorarlas en entrevista para comprender en qué situaciones se expresan con mayor o menor solidez.");

            // Contexto de recursos y telemetría conductual si viene rawAnswers
            if (rawAns != null)
            {
                bool hitZero = GetBool(rawAns, "reachedZeroStat", false);
                int zeroCount = (int)GetDouble(rawAns, "zeroStatMoments", 0);
                int friction = (int)GetDouble(rawAns, "socialFrictionCount", 0);
                ArrayList dLog = rawAns.ContainsKey("decisionLog") ? rawAns["decisionLog"] as ArrayList : null;

                H("2. Contexto de Recursos, Presión y Telemetría de Decisión");
                if (hitZero)
                    P(string.Format("Durante la partida algún recurso vital llegó a 0 ({0} registros). La evaluación NO se detuvo para preservar la muestra psicológica completa; el candidato continuó respondiendo bajo Presión ALTA. Este dato es exclusivamente descriptivo y no invalida sus puntajes.", zeroCount));
                else
                    P("Los recursos vitales se mantuvieron sobre 0 durante toda la evaluación, permitiendo sostener una experiencia continua sin agotamiento crítico.");

                if (friction > 0)
                    B(string.Format("Reparto de recursos: se detectó fricción social en {0} ocasión(es) donde algún tripulante quedó sin recibir ítems mientras otros sí recibieron.", friction));

                if (dLog != null && dLog.Count > 0)
                {
                    double sumSec = 0;
                    double maxSec = -1; string slowest = "";
                    double minSec = 1e9; string fastest = "";
                    foreach (object obj in dLog)
                    {
                        Dictionary<string, object> dl = AsDict(obj);
                        double sec = GetDouble(dl, "seconds", 0);
                        string title = "#" + GetString(dl, "eventId", "?") + " " + GetString(dl, "title", "");
                        sumSec += sec;
                        if (sec > maxSec) { maxSec = sec; slowest = title; }
                        if (sec < minSec) { minSec = sec; fastest = title; }
                    }
                    double avgSec = sumSec / dLog.Count;
                    B(string.Format("Latencia de respuesta: promedio {0:F1} s por decisión ({1} decisiones registradas).", avgSec, dLog.Count));
                    B(string.Format("Decisión más rápida: {0} ({1:F0} s) | Más reflexiva: {2} ({3:F0} s).", fastest, minSec, slowest, maxSec));
                }
            }

            H("3. Interpretación del Modo de Pensamiento (BTSA)");
            B(string.Format("Modo predominante: {0} — {1}", btsaPrimary, DescribeBtsa(btsaPrimary)));
            B(string.Format("Compatibilidad con el cargo: {0}.", TranslateCompat(btsaCompat)));
            B(string.Format("Consistencia de respuesta (ICR = {0:F0}): {1}", btsaIcr, DescribeBtsaIcr(btsaIcr)));
            B(string.Format("Cambio entre bloques (thinkingDelta = {0:F2}): {1}", btsaDelta, DescribeBtsaDelta(btsaDelta)));
            if (btsaTie)
                B("EMPATE DETECTADO: no existe un único cuadrante predominante aislado. Debe leerse como perfil combinado junto con ICR y thinkingDelta.");
            md.AppendLine();

            H("4. Interpretación del Estilo Conductual (DISC)");
            B(string.Format("Estilo predominante: {0} — {1}", discPrimary, DescribeDisc(discPrimary)));
            B(string.Format("Compatibilidad con el cargo: {0}.", TranslateCompat(discCompat)));
            B(string.Format("Concentración geométrica (ID_DISC = {0:F3}): {1}", discConc, DescribeDiscConc(discConc)));
            B(string.Format("Variación entre bloques (adaptationDelta = {0:F3}): {1}", discDelta, DescribeDiscDelta(discDelta)));
            if (discTie)
                B("EMPATE DETECTADO: el estilo conductual no presenta un predominio único; debe interpretarse como combinación equilibrada de los factores empatados.");
            md.AppendLine();

            H("5. Interpretación de Competencias Laborales (BARS)");
            P(string.Format("Ajuste competencial global: {0} (cobertura ponderada de requerimientos: {1:P1}).", TranslateBarsCompat(barsCompat), barsCov));

            ArrayList list = bars.ContainsKey("list") ? bars["list"] as ArrayList : null;
            if (list != null && list.Count > 0)
            {
                List<string> interviewQs = new List<string>();
                foreach (object item in list)
                {
                    Dictionary<string, object> c = AsDict(item);
                    string code = GetString(c, "code", "?");
                    double req = GetDouble(c, "req", 0);
                    double score = GetDouble(c, "finalScore", 0);
                    double pct = GetDouble(c, "pct", 0);
                    double gap = GetDouble(c, "gap", 0);
                    double sd = GetDouble(c, "sd", 0);
                    string level = GetString(c, "level", "?");
                    string varCat = GetString(c, "varCat", "Baja");
                    bool erratic = GetBool(c, "erratic", false);

                    string status = gap <= -15 ? "Foco de desarrollo" : "Dentro/sobre lo esperado";
                    B(string.Format("{0} ({1}): Observado {2:F0}% (score {3:F2}/5) vs Requerido {4:F0}% | Gap {5:+0;-0;0} | Nivel: {6} | Variabilidad: {7} (DE {8:F2}) → {9}.",
                        TranslateComp(code), code, pct, score, req, gap, TranslateLevel(level), varCat, sd, status));

                    if (gap <= -15)
                        interviewQs.Add(GetStarGapQuestion(code));
                    else if (erratic)
                        interviewQs.Add(GetStarVariabilityQuestion(code));
                }

                if (interviewQs.Count > 0)
                {
                    H("6. Guía de Entrevista de Validación (Basada en Manual v4 §12 y Matriz BARS HumanNet)");
                    if (btsaCompat == "Partial" || btsaCompat == "Distant")
                        B("BTSA (Ajuste " + TranslateCompat(btsaCompat) + "): \"Cuéntame una situación laboral donde debiste abordar un problema usando un enfoque distinto al que te sale más natural (ej. más estructurado o más exploratorio). ¿Qué hiciste y qué resultado obtuviste?\"");
                    if (discCompat == "Partial" || discCompat == "Distant")
                        B("DISC (Ajuste " + TranslateCompat(discCompat) + "): \"Describe una experiencia en que el cargo o el equipo te exigió actuar con un estilo diferente al tuyo habitual. ¿Cómo te adaptaste y qué costo percibiste?\"");
                    for (int i = 0; i < interviewQs.Count; i++)
                        B(interviewQs[i]);
                }
            }
            else
            {
                P("Este archivo es un resumen compacto (*_resumen.json). Para ver el detalle por competencia y preguntas de entrevista, carga el JSON completo exportado desde TrekkyWeb ('Descargar JSON').");
            }

            H("Nota Metodológica");
            P("Los umbrales de consistencia, dispersión, cambio entre bloques y Gap (±15) son reglas operacionales internas de Trekky Mountain sujetas a validación psicométrica empírica.");

            _lastExportText = md.ToString();
            _btnExport.Enabled = true;
            _rtbOutput.SelectionStart = 0;
            _rtbOutput.ScrollToCaret();
        }

        private void AppendHeading(string text)
        {
            _rtbOutput.SelectionStart = _rtbOutput.TextLength;
            _rtbOutput.SelectionColor = Color.FromArgb(255, 181, 71); // #ffb547 amber
            _rtbOutput.SelectionFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            _rtbOutput.AppendText("\r\n" + text + "\r\n");
            _rtbOutput.SelectionColor = _rtbOutput.ForeColor;
            _rtbOutput.SelectionFont = _rtbOutput.Font;
        }

        private void AppendBody(string text)
        {
            _rtbOutput.SelectionStart = _rtbOutput.TextLength;
            _rtbOutput.SelectionColor = Color.FromArgb(228, 240, 252);
            _rtbOutput.SelectionFont = new Font("Segoe UI", 9.8f, FontStyle.Regular);
            _rtbOutput.AppendText(text + "\r\n");
        }

        // --- Traductores y descripciones detalladas para psicólogos ---
        private static string NormalizeBtsa(string raw)
        {
            if (raw.StartsWith("FI")) return "FI";
            if (raw.StartsWith("FD")) return "FD";
            if (raw.StartsWith("BI")) return "BI";
            if (raw.StartsWith("BD")) return "BD";
            return raw;
        }

        private static string DescribeBtsa(string q)
        {
            switch (q)
            {
                case "FI": return "Lógico-Estructurado: tiende a ordenar antecedentes, establecer criterios objetivos, analizar causas y priorizar resultados verificables antes de actuar.";
                case "FD": return "Estratega-Creativo: tiende a ampliar la mirada, conectar posibilidades, anticipar escenarios futuros y generar alternativas innovadoras frente a la ambigüedad.";
                case "BI": return "Hacedor-Detallista: tiende a traducir las demandas en pasos concretos, sostener procedimientos, supervisar detalles operativos y asegurar continuidad.";
                case "BD": return "Empático-Armonizador: tiende a considerar el contexto interpersonal, el impacto de las decisiones en las personas y la construcción de acuerdos y cohesión.";
                default: return q;
            }
        }

        private static string DescribeBtsaIcr(double icr)
        {
            if (icr > 80) return "Consistencia alta — patrón claramente diferenciado entre modos opuestos.";
            if (icr > 40) return "Consistencia moderada — patrón interpretable con diferenciación intermedia.";
            return "Consistencia limitada — baja diferenciación entre modos opuestos; requiere lectura cautelosa (no implica engaño intencional).";
        }

        private static string DescribeBtsaDelta(double d)
        {
            if (d < 25) return "Cambio bajo — distribución relativamente estable entre el bloque inicial (Fases I+II) y el final (Fases III+IV).";
            if (d < 60) return "Cambio moderado — redistribución parcial de modos de pensamiento a lo largo de la experiencia.";
            return "Cambio alto — redistribución marcada entre inicio y cierre; no permite por sí solo inferir burnout o estrés sin evidencia adicional.";
        }

        private static string DescribeDisc(string d)
        {
            switch (d)
            {
                case "D": return "Dominancia (D): orientado a la acción, la decisión directa, los resultados y la superación de obstáculos.";
                case "I": return "Influencia (I): orientado a la interacción, la comunicación persuasiva, el optimismo y la movilización social.";
                case "S": return "Estabilidad (S): orientado a la cooperación constante, la armonía, la escucha y la continuidad operativa.";
                case "C": return "Cumplimiento (C): orientado a la precisión, el análisis cuidadoso, los estándares altos y la prevención de errores.";
                default: return d;
            }
        }

        private static string DescribeDiscConc(double c)
        {
            if (c < 0.95) return "Concentración alta — respuestas agrupadas en una zona reconocible del modelo.";
            if (c < 1.20) return "Concentración moderada — combina tendencias manteniendo una orientación identificable.";
            return "Concentración baja — respuestas ampliamente distribuidas; el estilo puede depender más del contexto.";
        }

        private static string DescribeDiscDelta(double d)
        {
            if (d < 1.0) return "Variación baja — patrón final próximo al patrón inicial.";
            if (d < 2.0) return "Variación moderada — desplazamiento apreciable entre el bloque inicial y el final.";
            return "Variación alta — cambio marcado entre ambos bloques; debe leerse como variación descriptiva, no como estrés o falsificación.";
        }

        private static string TranslateCompat(string c)
        {
            switch (c)
            {
                case "Direct": return "Ajuste sólido (coincidencia directa)";
                case "Secondary": return "Ajuste moderado (tendencia secundaria)";
                case "Partial": return "Ajuste limitado (cuadrante adyacente)";
                case "Distant": return "Ajuste insuficiente (opuesto/distante)";
                default: return c;
            }
        }

        private static string TranslateBarsCompat(string c)
        {
            switch (c)
            {
                case "Favored": return "Ajuste sólido";
                case "Partial": return "Ajuste moderado";
                case "Limited": return "Ajuste insuficiente";
                case "NotConclusive": return "Resultado no concluyente";
                default: return c;
            }
        }

        private static string TranslateLevel(string l)
        {
            switch (l)
            {
                case "Solid": return "Sólido";
                case "Functional": return "Funcional";
                case "Development": return "En desarrollo";
                case "Review": return "Bajo / En revisión";
                default: return l;
            }
        }

        private static string GetStarGapQuestion(string code)
        {
            switch (code)
            {
                case "APR": return "APR (Brecha — Análisis de problemas): \"Cuéntame de un problema complejo donde los datos iniciales no coincidían con lo esperado. ¿Cómo separaste síntomas de causa raíz y qué variable conectaste para resolverlo?\"";
                case "COM": return "COM (Brecha — Comunicación): \"Describe una situación en que debiste explicar un tema complejo o un cambio rápido a personas con distinto perfil. ¿Cómo adaptaste el mensaje y verificaste que se entendió?\"";
                case "LID": return "LID (Brecha — Liderazgo): \"Relata una ocasión en que hubo confusión de roles o baja dirección en tu equipo. ¿Cómo movilizaste al grupo, delegaste según fortalezas y diste seguimiento?\"";
                case "PYO": return "PYO (Brecha — Planificación y organización): \"Cuéntame cuando un plan cambió abruptamente por falta de tiempo o recursos. ¿Cómo repriorizaste frentes paralelos y qué control instalaste para cumplir?\"";
                case "TAP": return "TAP (Brecha — Tolerancia a la presión): \"Describe un escenario crítico con varias urgencias simultáneas. ¿Cómo mantuviste claridad, reordenaste prioridades y cuidaste la calidad bajo presión?\"";
                case "TEE": return "TEE (Brecha — Trabajo en equipo): \"Háblame de una situación en que dependías del trabajo de otro y existía tensión previa. ¿Qué hiciste proactivamente para destrabar el acuerdo y ayudar al resultado común?\"";
                case "TFR": return "TFR (Brecha — Tolerancia a la frustración): \"Cuéntame de un bloqueo importante o pérdida de avance que te obligó a rehacer parte del trabajo. ¿Cómo regulaste la frustración y transformaste el error en acción?\"";
                case "CTD": return "CTD (Brecha — Toma de decisiones): \"Describe una decisión difícil con información incompleta y riesgo real. ¿Qué alternativas comparaste, cuál elegiste y cómo te ajustaste si aparecieron nuevos datos?\"";
                default: return code + " (Brecha): \"Describe un ejemplo conductual reciente relacionado con esta competencia y el resultado obtenido.\"";
            }
        }

        private static string GetStarVariabilityQuestion(string code)
        {
            switch (code)
            {
                case "APR": return "APR (Variabilidad alta): \"¿En qué condiciones logras analizar causas de fondo con calma y en qué situaciones tiendes a reaccionar solo ante lo inmediato?\"";
                case "COM": return "COM (Variabilidad alta): \"¿Cuándo te resulta más fácil confirmar entendimiento y adaptar tu mensaje, y en qué contextos se te hace más difícil?\"";
                case "LID": return "LID (Variabilidad alta): \"¿En qué escenarios delegas y acompañas con claridad, y en cuáles terminas asumiendo la tarea solo?\"";
                case "PYO": return "PYO (Variabilidad alta): \"¿Qué tipo de demandas te permiten anticipar contingencias y cuáles te llevan a operar sobre la marcha?\"";
                case "TAP": return "TAP (Variabilidad alta): \"¿Qué factores de presión mantienen tu estabilidad y cuáles te generan pérdida de claridad o prisa excesiva?\"";
                case "TEE": return "TEE (Variabilidad alta): \"¿En qué contextos colaboras proactivamente y en cuáles prefieres enfocarte únicamente en tu tarea individual?\"";
                case "TFR": return "TFR (Variabilidad alta): \"¿Qué tipo de obstáculos logras reencuadrar rápido y cuáles te afectan más en la continuidad?\"";
                case "CTD": return "CTD (Variabilidad alta): \"¿En qué situaciones ponderas riesgos con rigor y en cuáles decides con rapidez sin revisar todas las variables?\"";
                default: return code + " (Variabilidad alta): \"¿En qué condiciones cambia tu forma habitual de ejercer esta competencia?\"";
            }
        }

        private static string TranslateComp(string code)
        {
            switch (code)
            {
                case "APR": return "Análisis de problemas";
                case "COM": return "Comunicación";
                case "LID": return "Liderazgo";
                case "PYO": return "Planificación y organización";
                case "TAP": return "Tolerancia a la presión";
                case "TEE": return "Trabajo en equipo";
                case "TFR": return "Tolerancia a la frustración";
                case "CTD": return "Capacidad de toma de decisiones";
                default: return code;
            }
        }

        // --- Helpers JSON seguros ---
        private static Dictionary<string, object> AsDict(object o)
        {
            return o as Dictionary<string, object> ?? new Dictionary<string, object>();
        }
        private static object GetObj(Dictionary<string, object> d, string k)
        {
            object v; return d.TryGetValue(k, out v) ? v : null;
        }
        private static string GetString(Dictionary<string, object> d, string k, string def)
        {
            object v; return (d.TryGetValue(k, out v) && v != null) ? v.ToString() : def;
        }
        private static double GetDouble(Dictionary<string, object> d, string k, double def)
        {
            object v;
            if (!d.TryGetValue(k, out v) || v == null) return def;
            double res;
            return double.TryParse(v.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out res) ? res : def;
        }
        private static bool GetBool(Dictionary<string, object> d, string k, bool def)
        {
            object v;
            if (!d.TryGetValue(k, out v) || v == null) return def;
            bool b;
            return bool.TryParse(v.ToString(), out b) ? b : def;
        }
        private static bool IsTie(Dictionary<string, object> d)
        {
            if (GetBool(d, "hasTie", false)) return true;
            if (d.ContainsKey("tie") && d["tie"] is ArrayList)
                return ((ArrayList)d["tie"]).Count > 1;
            return false;
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
