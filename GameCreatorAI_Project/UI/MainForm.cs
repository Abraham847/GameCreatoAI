
using System;
using System.Windows.Forms;
using GameCreatorAI.Core;
using System.Collections.Generic;

namespace GameCreatorAI.UI
{
    public partial class MainForm : Form
    {
        private Button myButton;
        private ListBox outputListBox;
        private GameEngine engine;
        private AISystem ai;

        public MainForm()
        {
            InitializeComponent();
            InitializeGameComponents();
        }

        private void InitializeComponent()
        {
            this.myButton = new Button();
            this.outputListBox = new ListBox();
            this.SuspendLayout();
            // 
            // myButton
            // 
            this.myButton.Location = new System.Drawing.Point(12, 12);
            this.myButton.Name = "myButton";
            this.myButton.Size = new System.Drawing.Size(111, 23);
            this.myButton.TabIndex = 0;
            this.myButton.Text = "Run AI Task";
            this.myButton.UseVisualStyleBackColor = true;
            this.myButton.Click += new System.EventHandler(this.MyButton_Click);
            // 
            // outputListBox
            // 
            this.outputListBox.FormattingEnabled = true;
            this.outputListBox.ItemHeight = 15;
            this.outputListBox.Location = new System.Drawing.Point(12, 41);
            this.outputListBox.Name = "outputListBox";
            this.outputListBox.Size = new System.Drawing.Size(460, 199);
            this.outputListBox.TabIndex = 1;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(484, 261);
            this.Controls.Add(this.outputListBox);
            this.Controls.Add(this.myButton);
            this.Name = "MainForm";
            this.Text = "Game Creator AI";
            this.ResumeLayout(false);
        }

        private void InitializeGameComponents()
        {
            engine = new GameEngine { GameName = "MiJuegoIA" };
            var nodeManager = new NodeManager();
            var security = new SecurityManager();
            var apiService = new APIService();
            ai = new AISystem(nodeManager, security, apiService);

            engine.Levels.Add("Nivel 1 - Bosque");
            engine.Levels.Add("Nivel 2 - Mazmorra");
            ai.GenerateNode("Enemigo");
            ai.GenerateNode("NPC");
            ai.GenerateNode("Puzzle");
        }

        private async void MyButton_Click(object sender, EventArgs e)
        {
            outputListBox.Items.Clear();
            string generatedCode = ai.GenerateCode("Ataque del enemigo");
            outputListBox.Items.Add("Código generado por IA:");
            outputListBox.Items.Add(generatedCode);

            await ai.FetchDataFromAPI("Clima en el nivel 1");
            outputListBox.Items.Add("Datos de API obtenidos.");

            outputListBox.Items.Add("");
            outputListBox.Items.Add("Nodos:");
            var nodes = ai.GetNodes();
            foreach (var node in nodes)
            {
                outputListBox.Items.Add(node);
            }

            engine.StartGame();
            outputListBox.Items.Add("");
            outputListBox.Items.Add("Juego listo con IA avanzada y nodos dinámicos.");
        }
    }
}
