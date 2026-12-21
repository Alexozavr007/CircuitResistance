namespace CircuitResistance.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            tlpMain = new TableLayoutPanel();
            pnlLeft = new Panel();
            grpLoose = new GroupBox();
            lstLoose = new ListBox();
            grpEditor = new GroupBox();
            tlpEditor = new TableLayoutPanel();
            lblKind = new Label();
            cmbKind = new ComboBox();
            lblName = new Label();
            txtName = new TextBox();
            lblValue = new Label();
            flpValue = new FlowLayoutPanel();
            numValue = new NumericUpDown();
            cmbUnit = new ComboBox();
            flpEditorButtons = new FlowLayoutPanel();
            btnAdd = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            grpActions = new GroupBox();
            flpActions = new FlowLayoutPanel();
            btnSeries = new Button();
            btnParallel = new Button();
            lblTarget = new Label();
            btnDisconnect = new Button();
            btnToggle = new Button();
            btnExample = new Button();
            btnClear = new Button();
            lblHelp = new Label();
            grpTree = new GroupBox();
            tree = new TreeView();
            grpResult = new GroupBox();
            txtSteps = new TextBox();
            lblTotal = new Label();
            grpSchematic = new GroupBox();
            schematic = new SchematicPanel();
            tlpMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            grpLoose.SuspendLayout();
            grpEditor.SuspendLayout();
            tlpEditor.SuspendLayout();
            flpValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numValue).BeginInit();
            flpEditorButtons.SuspendLayout();
            grpActions.SuspendLayout();
            flpActions.SuspendLayout();
            grpTree.SuspendLayout();
            grpResult.SuspendLayout();
            grpSchematic.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 3;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 255F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlLeft, 0, 0);
            tlpMain.Controls.Add(grpActions, 1, 0);
            tlpMain.Controls.Add(grpTree, 2, 0);
            tlpMain.Controls.Add(grpResult, 0, 1);
            tlpMain.Controls.Add(grpSchematic, 1, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(6);
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpMain.Size = new Size(1282, 853);
            tlpMain.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(grpLoose);
            pnlLeft.Controls.Add(grpEditor);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(6, 6);
            pnlLeft.Margin = new Padding(0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(350, 454);
            pnlLeft.TabIndex = 0;
            // 
            // grpLoose
            // 
            grpLoose.Controls.Add(lstLoose);
            grpLoose.Dock = DockStyle.Fill;
            grpLoose.Location = new Point(0, 190);
            grpLoose.Name = "grpLoose";
            grpLoose.Size = new Size(350, 264);
            grpLoose.TabIndex = 1;
            grpLoose.TabStop = false;
            grpLoose.Text = "Не під'єднані елементи (Ctrl/Shift — кілька)";
            // 
            // lstLoose
            // 
            lstLoose.Dock = DockStyle.Fill;
            lstLoose.FormattingEnabled = true;
            lstLoose.IntegralHeight = false;
            lstLoose.Location = new Point(3, 21);
            lstLoose.Name = "lstLoose";
            lstLoose.SelectionMode = SelectionMode.MultiExtended;
            lstLoose.Size = new Size(344, 240);
            lstLoose.TabIndex = 0;
            lstLoose.SelectedIndexChanged += lstLoose_SelectedIndexChanged;
            lstLoose.Format += lstLoose_Format;
            lstLoose.DoubleClick += lstLoose_DoubleClick;
            // 
            // grpEditor
            // 
            grpEditor.Controls.Add(tlpEditor);
            grpEditor.Dock = DockStyle.Top;
            grpEditor.Location = new Point(0, 0);
            grpEditor.Name = "grpEditor";
            grpEditor.Size = new Size(350, 190);
            grpEditor.TabIndex = 0;
            grpEditor.TabStop = false;
            grpEditor.Text = "Елемент";
            // 
            // tlpEditor
            // 
            tlpEditor.ColumnCount = 2;
            tlpEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tlpEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpEditor.Controls.Add(lblKind, 0, 0);
            tlpEditor.Controls.Add(cmbKind, 1, 0);
            tlpEditor.Controls.Add(lblName, 0, 1);
            tlpEditor.Controls.Add(txtName, 1, 1);
            tlpEditor.Controls.Add(lblValue, 0, 2);
            tlpEditor.Controls.Add(flpValue, 1, 2);
            tlpEditor.Controls.Add(flpEditorButtons, 0, 3);
            tlpEditor.Dock = DockStyle.Fill;
            tlpEditor.Location = new Point(3, 21);
            tlpEditor.Name = "tlpEditor";
            tlpEditor.RowCount = 4;
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpEditor.Size = new Size(344, 166);
            tlpEditor.TabIndex = 0;
            // 
            // lblKind
            // 
            lblKind.Anchor = AnchorStyles.Left;
            lblKind.AutoSize = true;
            lblKind.Location = new Point(3, 8);
            lblKind.Name = "lblKind";
            lblKind.Size = new Size(35, 19);
            lblKind.TabIndex = 0;
            lblKind.Text = "Тип:";
            // 
            // cmbKind
            // 
            cmbKind.Dock = DockStyle.Fill;
            cmbKind.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKind.FormattingEnabled = true;
            cmbKind.Items.AddRange(new object[] { "Резистор", "Лампа", "Реостат", "Нагрівальний елемент" });
            cmbKind.Location = new Point(73, 3);
            cmbKind.Name = "cmbKind";
            cmbKind.Size = new Size(268, 25);
            cmbKind.TabIndex = 1;
            cmbKind.SelectedIndexChanged += cmbKind_SelectedIndexChanged;
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Location = new Point(3, 44);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 19);
            lblName.TabIndex = 2;
            lblName.Text = "Назва:";
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(73, 39);
            txtName.Name = "txtName";
            txtName.Size = new Size(268, 25);
            txtName.TabIndex = 3;
            // 
            // lblValue
            // 
            lblValue.Anchor = AnchorStyles.Left;
            lblValue.AutoSize = true;
            lblValue.Location = new Point(3, 80);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(42, 19);
            lblValue.TabIndex = 4;
            lblValue.Text = "Опір:";
            // 
            // flpValue
            // 
            flpValue.Controls.Add(numValue);
            flpValue.Controls.Add(cmbUnit);
            flpValue.Dock = DockStyle.Fill;
            flpValue.Location = new Point(70, 72);
            flpValue.Margin = new Padding(0);
            flpValue.Name = "flpValue";
            flpValue.Size = new Size(274, 36);
            flpValue.TabIndex = 5;
            flpValue.WrapContents = false;
            // 
            // numValue
            // 
            numValue.DecimalPlaces = 3;
            numValue.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numValue.Location = new Point(3, 3);
            numValue.Margin = new Padding(3, 3, 6, 3);
            numValue.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numValue.Name = "numValue";
            numValue.Size = new Size(150, 25);
            numValue.TabIndex = 0;
            numValue.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Items.AddRange(new object[] { "Ом", "кОм", "МОм" });
            cmbUnit.Location = new Point(162, 3);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(80, 25);
            cmbUnit.TabIndex = 1;
            // 
            // flpEditorButtons
            // 
            tlpEditor.SetColumnSpan(flpEditorButtons, 2);
            flpEditorButtons.Controls.Add(btnAdd);
            flpEditorButtons.Controls.Add(btnSave);
            flpEditorButtons.Controls.Add(btnDelete);
            flpEditorButtons.Dock = DockStyle.Fill;
            flpEditorButtons.Location = new Point(0, 108);
            flpEditorButtons.Margin = new Padding(0);
            flpEditorButtons.Name = "flpEditorButtons";
            flpEditorButtons.Size = new Size(344, 58);
            flpEditorButtons.TabIndex = 6;
            flpEditorButtons.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 32);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(109, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 32);
            btnSave.TabIndex = 1;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(215, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 32);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // grpActions
            // 
            grpActions.Controls.Add(flpActions);
            grpActions.Dock = DockStyle.Fill;
            grpActions.Location = new Point(359, 9);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(249, 448);
            grpActions.TabIndex = 1;
            grpActions.TabStop = false;
            grpActions.Text = "З'єднання";
            // 
            // flpActions
            // 
            flpActions.AutoScroll = true;
            flpActions.Controls.Add(btnSeries);
            flpActions.Controls.Add(btnParallel);
            flpActions.Controls.Add(lblTarget);
            flpActions.Controls.Add(btnDisconnect);
            flpActions.Controls.Add(btnToggle);
            flpActions.Controls.Add(btnExample);
            flpActions.Controls.Add(btnClear);
            flpActions.Controls.Add(lblHelp);
            flpActions.Dock = DockStyle.Fill;
            flpActions.FlowDirection = FlowDirection.TopDown;
            flpActions.Location = new Point(3, 21);
            flpActions.Name = "flpActions";
            flpActions.Size = new Size(243, 424);
            flpActions.TabIndex = 0;
            flpActions.WrapContents = false;
            // 
            // btnSeries
            // 
            btnSeries.Location = new Point(3, 3);
            btnSeries.Name = "btnSeries";
            btnSeries.Size = new Size(210, 38);
            btnSeries.TabIndex = 0;
            btnSeries.Text = "Приєднати послідовно  →";
            btnSeries.UseVisualStyleBackColor = true;
            btnSeries.Click += btnSeries_Click;
            // 
            // btnParallel
            // 
            btnParallel.Location = new Point(3, 47);
            btnParallel.Name = "btnParallel";
            btnParallel.Size = new Size(210, 38);
            btnParallel.TabIndex = 1;
            btnParallel.Text = "Приєднати паралельно  →";
            btnParallel.UseVisualStyleBackColor = true;
            btnParallel.Click += btnParallel_Click;
            // 
            // lblTarget
            // 
            lblTarget.AutoSize = true;
            lblTarget.ForeColor = Color.DarkBlue;
            lblTarget.Location = new Point(3, 94);
            lblTarget.Margin = new Padding(3, 6, 3, 6);
            lblTarget.MaximumSize = new Size(210, 0);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(179, 19);
            lblTarget.TabIndex = 2;
            lblTarget.Text = "Приєднати до: усього кола";
            // 
            // btnDisconnect
            // 
            btnDisconnect.Location = new Point(3, 122);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(210, 38);
            btnDisconnect.TabIndex = 3;
            btnDisconnect.Text = "←  Від'єднати";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // btnToggle
            // 
            btnToggle.Location = new Point(3, 166);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(210, 38);
            btnToggle.TabIndex = 4;
            btnToggle.Text = "⇄  Послідовно / паралельно";
            btnToggle.UseVisualStyleBackColor = true;
            btnToggle.Click += btnToggle_Click;
            // 
            // btnExample
            // 
            btnExample.Location = new Point(3, 217);
            btnExample.Margin = new Padding(3, 10, 3, 3);
            btnExample.Name = "btnExample";
            btnExample.Size = new Size(210, 32);
            btnExample.TabIndex = 5;
            btnExample.Text = "Приклад кола";
            btnExample.UseVisualStyleBackColor = true;
            btnExample.Click += btnExample_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(3, 255);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(210, 32);
            btnClear.TabIndex = 6;
            btnClear.Text = "Очистити все";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblHelp
            // 
            lblHelp.AutoSize = true;
            lblHelp.Font = new Font("Segoe UI", 8.5F);
            lblHelp.ForeColor = Color.DimGray;
            lblHelp.Location = new Point(3, 298);
            lblHelp.Margin = new Padding(3, 8, 3, 3);
            lblHelp.MaximumSize = new Size(210, 0);
            lblHelp.Name = "lblHelp";
            lblHelp.Size = new Size(199, 105);
            lblHelp.TabIndex = 7;
            lblHelp.Text = "1. «Додати» — елемент з'явиться в списку зліва.\r\n2. Виділіть його в списку.\r\n3. У дереві виберіть, ДО ЧОГО приєднати.\r\n4. «Приєднати послідовно / паралельно».";
            // 
            // grpTree
            // 
            grpTree.Controls.Add(tree);
            grpTree.Dock = DockStyle.Fill;
            grpTree.Location = new Point(614, 9);
            grpTree.Name = "grpTree";
            grpTree.Size = new Size(659, 448);
            grpTree.TabIndex = 2;
            grpTree.TabStop = false;
            grpTree.Text = "Коло (дерево з'єднань між A і B)";
            // 
            // tree
            // 
            tree.Dock = DockStyle.Fill;
            tree.HideSelection = false;
            tree.Location = new Point(3, 21);
            tree.Name = "tree";
            tree.ShowNodeToolTips = true;
            tree.Size = new Size(653, 424);
            tree.TabIndex = 0;
            tree.AfterSelect += tree_AfterSelect;
            // 
            // grpResult
            // 
            grpResult.Controls.Add(txtSteps);
            grpResult.Controls.Add(lblTotal);
            grpResult.Dock = DockStyle.Fill;
            grpResult.Location = new Point(9, 463);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(344, 381);
            grpResult.TabIndex = 3;
            grpResult.TabStop = false;
            grpResult.Text = "Результат";
            // 
            // txtSteps
            // 
            txtSteps.BackColor = Color.White;
            txtSteps.Dock = DockStyle.Fill;
            txtSteps.Font = new Font("Consolas", 10F);
            txtSteps.Location = new Point(3, 65);
            txtSteps.Multiline = true;
            txtSteps.Name = "txtSteps";
            txtSteps.ReadOnly = true;
            txtSteps.ScrollBars = ScrollBars.Both;
            txtSteps.Size = new Size(338, 313);
            txtSteps.TabIndex = 1;
            txtSteps.WordWrap = false;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Top;
            lblTotal.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkBlue;
            lblTotal.Location = new Point(3, 21);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(338, 44);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "R заг = —";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpSchematic
            // 
            tlpMain.SetColumnSpan(grpSchematic, 2);
            grpSchematic.Controls.Add(schematic);
            grpSchematic.Dock = DockStyle.Fill;
            grpSchematic.Location = new Point(359, 463);
            grpSchematic.Name = "grpSchematic";
            grpSchematic.Size = new Size(914, 381);
            grpSchematic.TabIndex = 4;
            grpSchematic.TabStop = false;
            grpSchematic.Text = "Схема (клікніть на елемент, щоб вибрати його)";
            // 
            // schematic
            // 
            schematic.AutoScroll = true;
            schematic.BackColor = Color.White;
            schematic.Dock = DockStyle.Fill;
            schematic.Location = new Point(3, 21);
            schematic.Name = "schematic";
            schematic.Size = new Size(908, 357);
            schematic.TabIndex = 0;
            schematic.NodeClicked += schematic_NodeClicked;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1282, 853);
            Controls.Add(tlpMain);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1100, 720);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Калькулятор опору електричного кола";
            tlpMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            grpLoose.ResumeLayout(false);
            grpEditor.ResumeLayout(false);
            tlpEditor.ResumeLayout(false);
            tlpEditor.PerformLayout();
            flpValue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numValue).EndInit();
            flpEditorButtons.ResumeLayout(false);
            grpActions.ResumeLayout(false);
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            grpTree.ResumeLayout(false);
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            grpSchematic.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpMain;
        private Panel pnlLeft;
        private GroupBox grpEditor;
        private TableLayoutPanel tlpEditor;
        private Label lblKind;
        private ComboBox cmbKind;
        private Label lblName;
        private TextBox txtName;
        private Label lblValue;
        private FlowLayoutPanel flpValue;
        private NumericUpDown numValue;
        private ComboBox cmbUnit;
        private FlowLayoutPanel flpEditorButtons;
        private Button btnAdd;
        private Button btnSave;
        private Button btnDelete;
        private GroupBox grpLoose;
        private ListBox lstLoose;
        private GroupBox grpActions;
        private FlowLayoutPanel flpActions;
        private Button btnSeries;
        private Button btnParallel;
        private Label lblTarget;
        private Button btnDisconnect;
        private Button btnToggle;
        private Button btnExample;
        private Button btnClear;
        private Label lblHelp;
        private GroupBox grpTree;
        private TreeView tree;
        private GroupBox grpResult;
        private TextBox txtSteps;
        private Label lblTotal;
        private GroupBox grpSchematic;
        private SchematicPanel schematic;
    }
}
