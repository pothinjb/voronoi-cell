namespace VoronoiCell.Viewer
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlControls = new System.Windows.Forms.Panel();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.btnCost = new System.Windows.Forms.Button();
            this.grpSteps = new System.Windows.Forms.GroupBox();
            this.lblStep = new System.Windows.Forms.Label();
            this.btnResult = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.grpDisplay = new System.Windows.Forms.GroupBox();
            this.chkPopulation = new System.Windows.Forms.CheckBox();
            this.chkLabels = new System.Windows.Forms.CheckBox();
            this.chkDisk = new System.Windows.Forms.CheckBox();
            this.chkDiagram = new System.Windows.Forms.CheckBox();
            this.grpCell = new System.Windows.Forms.GroupBox();
            this.lblSitePoint = new System.Windows.Forms.Label();
            this.nudSite = new System.Windows.Forms.NumericUpDown();
            this.lblSite = new System.Windows.Forms.Label();
            this.cboRun = new System.Windows.Forms.ComboBox();
            this.lblRun = new System.Windows.Forms.Label();
            this.grpSites = new System.Windows.Forms.GroupBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.nudSeed = new System.Windows.Forms.NumericUpDown();
            this.lblSeed = new System.Windows.Forms.Label();
            this.nudCount = new System.Windows.Forms.NumericUpDown();
            this.lblCount = new System.Windows.Forms.Label();
            this.cboScenario = new System.Windows.Forms.ComboBox();
            this.lblScenario = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMouse = new System.Windows.Forms.ToolStripStatusLabel();
            this.canvas = new VoronoiCell.Viewer.CellCanvas();
            this.pnlControls.SuspendLayout();
            this.grpSteps.SuspendLayout();
            this.grpDisplay.SuspendLayout();
            this.grpCell.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSite)).BeginInit();
            this.grpSites.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlControls
            //
            this.pnlControls.Controls.Add(this.txtResults);
            this.pnlControls.Controls.Add(this.btnCost);
            this.pnlControls.Controls.Add(this.grpSteps);
            this.pnlControls.Controls.Add(this.grpDisplay);
            this.pnlControls.Controls.Add(this.grpCell);
            this.pnlControls.Controls.Add(this.grpSites);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlControls.Location = new System.Drawing.Point(0, 0);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(360, 818);
            this.pnlControls.TabIndex = 0;
            //
            // txtResults
            //
            this.txtResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResults.BackColor = System.Drawing.SystemColors.Window;
            this.txtResults.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtResults.Location = new System.Drawing.Point(8, 454);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtResults.Size = new System.Drawing.Size(344, 356);
            this.txtResults.TabIndex = 5;
            this.txtResults.WordWrap = false;
            //
            // btnCost
            //
            this.btnCost.Location = new System.Drawing.Point(8, 420);
            this.btnCost.Name = "btnCost";
            this.btnCost.Size = new System.Drawing.Size(344, 28);
            this.btnCost.TabIndex = 4;
            this.btnCost.Text = "Cost versus n (uniform sites, then circle)";
            this.btnCost.UseVisualStyleBackColor = true;
            this.btnCost.Click += new System.EventHandler(this.btnCost_Click);
            //
            // grpSteps
            //
            this.grpSteps.Controls.Add(this.lblStep);
            this.grpSteps.Controls.Add(this.btnResult);
            this.grpSteps.Controls.Add(this.btnNext);
            this.grpSteps.Controls.Add(this.btnPrevious);
            this.grpSteps.Location = new System.Drawing.Point(8, 332);
            this.grpSteps.Name = "grpSteps";
            this.grpSteps.Size = new System.Drawing.Size(344, 82);
            this.grpSteps.TabIndex = 3;
            this.grpSteps.TabStop = false;
            this.grpSteps.Text = "Step by step: the sites by increasing distance";
            //
            // lblStep
            //
            this.lblStep.AutoEllipsis = true;
            this.lblStep.Location = new System.Drawing.Point(10, 56);
            this.lblStep.Name = "lblStep";
            this.lblStep.Size = new System.Drawing.Size(326, 18);
            this.lblStep.TabIndex = 3;
            this.lblStep.Text = "Final result";
            //
            // btnResult
            //
            this.btnResult.Location = new System.Drawing.Point(232, 22);
            this.btnResult.Name = "btnResult";
            this.btnResult.Size = new System.Drawing.Size(104, 28);
            this.btnResult.TabIndex = 2;
            this.btnResult.Text = "Final result";
            this.btnResult.UseVisualStyleBackColor = true;
            this.btnResult.Click += new System.EventHandler(this.btnResult_Click);
            //
            // btnNext
            //
            this.btnNext.Location = new System.Drawing.Point(121, 22);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(104, 28);
            this.btnNext.TabIndex = 1;
            this.btnNext.Text = "Next site ▶";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            //
            // btnPrevious
            //
            this.btnPrevious.Location = new System.Drawing.Point(10, 22);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(104, 28);
            this.btnPrevious.TabIndex = 0;
            this.btnPrevious.Text = "◀ Previous";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            //
            // grpDisplay
            //
            this.grpDisplay.Controls.Add(this.chkPopulation);
            this.grpDisplay.Controls.Add(this.chkLabels);
            this.grpDisplay.Controls.Add(this.chkDisk);
            this.grpDisplay.Controls.Add(this.chkDiagram);
            this.grpDisplay.Location = new System.Drawing.Point(8, 252);
            this.grpDisplay.Name = "grpDisplay";
            this.grpDisplay.Size = new System.Drawing.Size(344, 74);
            this.grpDisplay.TabIndex = 2;
            this.grpDisplay.TabStop = false;
            this.grpDisplay.Text = "Display";
            //
            // chkPopulation
            //
            this.chkPopulation.AutoSize = true;
            this.chkPopulation.Location = new System.Drawing.Point(176, 46);
            this.chkPopulation.Name = "chkPopulation";
            this.chkPopulation.Size = new System.Drawing.Size(140, 19);
            this.chkPopulation.TabIndex = 3;
            this.chkPopulation.Text = "Population (20,000)";
            this.chkPopulation.UseVisualStyleBackColor = true;
            this.chkPopulation.CheckedChanged += new System.EventHandler(this.chkPopulation_CheckedChanged);
            //
            // chkLabels
            //
            this.chkLabels.AutoSize = true;
            this.chkLabels.Checked = true;
            this.chkLabels.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLabels.Location = new System.Drawing.Point(10, 46);
            this.chkLabels.Name = "chkLabels";
            this.chkLabels.Size = new System.Drawing.Size(150, 19);
            this.chkLabels.TabIndex = 2;
            this.chkLabels.Text = "Labels (up to 60 sites)";
            this.chkLabels.UseVisualStyleBackColor = true;
            this.chkLabels.CheckedChanged += new System.EventHandler(this.chkLabels_CheckedChanged);
            //
            // chkDisk
            //
            this.chkDisk.AutoSize = true;
            this.chkDisk.Checked = true;
            this.chkDisk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDisk.Location = new System.Drawing.Point(176, 22);
            this.chkDisk.Name = "chkDisk";
            this.chkDisk.Size = new System.Drawing.Size(150, 19);
            this.chkDisk.TabIndex = 1;
            this.chkDisk.Text = "Disk r, stop bisector";
            this.chkDisk.UseVisualStyleBackColor = true;
            this.chkDisk.CheckedChanged += new System.EventHandler(this.chkDisk_CheckedChanged);
            //
            // chkDiagram
            //
            this.chkDiagram.AutoSize = true;
            this.chkDiagram.Checked = true;
            this.chkDiagram.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDiagram.Location = new System.Drawing.Point(10, 22);
            this.chkDiagram.Name = "chkDiagram";
            this.chkDiagram.Size = new System.Drawing.Size(150, 19);
            this.chkDiagram.TabIndex = 0;
            this.chkDiagram.Text = "Whole diagram (gray)";
            this.chkDiagram.UseVisualStyleBackColor = true;
            this.chkDiagram.CheckedChanged += new System.EventHandler(this.chkDiagram_CheckedChanged);
            //
            // grpCell
            //
            this.grpCell.Controls.Add(this.lblSitePoint);
            this.grpCell.Controls.Add(this.nudSite);
            this.grpCell.Controls.Add(this.lblSite);
            this.grpCell.Controls.Add(this.cboRun);
            this.grpCell.Controls.Add(this.lblRun);
            this.grpCell.Location = new System.Drawing.Point(8, 164);
            this.grpCell.Name = "grpCell";
            this.grpCell.Size = new System.Drawing.Size(344, 82);
            this.grpCell.TabIndex = 1;
            this.grpCell.TabStop = false;
            this.grpCell.Text = "Cell";
            //
            // lblSitePoint
            //
            this.lblSitePoint.AutoEllipsis = true;
            this.lblSitePoint.Location = new System.Drawing.Point(170, 55);
            this.lblSitePoint.Name = "lblSitePoint";
            this.lblSitePoint.Size = new System.Drawing.Size(164, 18);
            this.lblSitePoint.TabIndex = 4;
            //
            // nudSite
            //
            this.nudSite.Location = new System.Drawing.Point(80, 52);
            this.nudSite.Maximum = new decimal(new int[] { 7, 0, 0, 0 });
            this.nudSite.Name = "nudSite";
            this.nudSite.Size = new System.Drawing.Size(80, 23);
            this.nudSite.TabIndex = 3;
            this.nudSite.ValueChanged += new System.EventHandler(this.nudSite_ValueChanged);
            //
            // lblSite
            //
            this.lblSite.AutoSize = true;
            this.lblSite.Location = new System.Drawing.Point(10, 55);
            this.lblSite.Name = "lblSite";
            this.lblSite.Size = new System.Drawing.Size(36, 15);
            this.lblSite.TabIndex = 2;
            this.lblSite.Text = "Site i";
            //
            // cboRun
            //
            this.cboRun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRun.FormattingEnabled = true;
            this.cboRun.Location = new System.Drawing.Point(80, 21);
            this.cboRun.Name = "cboRun";
            this.cboRun.Size = new System.Drawing.Size(254, 23);
            this.cboRun.TabIndex = 1;
            this.cboRun.SelectedIndexChanged += new System.EventHandler(this.cboRun_SelectedIndexChanged);
            //
            // lblRun
            //
            this.lblRun.AutoSize = true;
            this.lblRun.Location = new System.Drawing.Point(10, 25);
            this.lblRun.Name = "lblRun";
            this.lblRun.Size = new System.Drawing.Size(61, 15);
            this.lblRun.TabIndex = 0;
            this.lblRun.Text = "Algorithm";
            //
            // grpSites
            //
            this.grpSites.Controls.Add(this.lblHint);
            this.grpSites.Controls.Add(this.btnGenerate);
            this.grpSites.Controls.Add(this.nudSeed);
            this.grpSites.Controls.Add(this.lblSeed);
            this.grpSites.Controls.Add(this.nudCount);
            this.grpSites.Controls.Add(this.lblCount);
            this.grpSites.Controls.Add(this.cboScenario);
            this.grpSites.Controls.Add(this.lblScenario);
            this.grpSites.Location = new System.Drawing.Point(8, 8);
            this.grpSites.Name = "grpSites";
            this.grpSites.Size = new System.Drawing.Size(344, 150);
            this.grpSites.TabIndex = 0;
            this.grpSites.TabStop = false;
            this.grpSites.Text = "Sites";
            //
            // lblHint
            //
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblHint.Location = new System.Drawing.Point(10, 113);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(326, 32);
            this.lblHint.TabIndex = 7;
            this.lblHint.Text = "Left: select, drag or add a site. Right: remove a site, or pan. Wheel: zoom; right" +
    " double click: fit.";
            //
            // btnGenerate
            //
            this.btnGenerate.Location = new System.Drawing.Point(10, 82);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(324, 27);
            this.btnGenerate.TabIndex = 6;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // nudSeed
            //
            this.nudSeed.Location = new System.Drawing.Point(220, 52);
            this.nudSeed.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSeed.Name = "nudSeed";
            this.nudSeed.Size = new System.Drawing.Size(114, 23);
            this.nudSeed.TabIndex = 5;
            this.nudSeed.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblSeed
            //
            this.lblSeed.AutoSize = true;
            this.lblSeed.Location = new System.Drawing.Point(176, 55);
            this.lblSeed.Name = "lblSeed";
            this.lblSeed.Size = new System.Drawing.Size(32, 15);
            this.lblSeed.TabIndex = 4;
            this.lblSeed.Text = "Seed";
            //
            // nudCount
            //
            this.nudCount.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudCount.Location = new System.Drawing.Point(80, 52);
            this.nudCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCount.Name = "nudCount";
            this.nudCount.Size = new System.Drawing.Size(80, 23);
            this.nudCount.TabIndex = 3;
            this.nudCount.Value = new decimal(new int[] { 8, 0, 0, 0 });
            //
            // lblCount
            //
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(10, 55);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(45, 15);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "Sites n";
            //
            // cboScenario
            //
            this.cboScenario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScenario.FormattingEnabled = true;
            this.cboScenario.Location = new System.Drawing.Point(80, 21);
            this.cboScenario.Name = "cboScenario";
            this.cboScenario.Size = new System.Drawing.Size(254, 23);
            this.cboScenario.TabIndex = 1;
            this.cboScenario.SelectedIndexChanged += new System.EventHandler(this.cboScenario_SelectedIndexChanged);
            //
            // lblScenario
            //
            this.lblScenario.AutoSize = true;
            this.lblScenario.Location = new System.Drawing.Point(10, 25);
            this.lblScenario.Name = "lblScenario";
            this.lblScenario.Size = new System.Drawing.Size(52, 15);
            this.lblScenario.TabIndex = 0;
            this.lblScenario.Text = "Scenario";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblMouse});
            this.statusStrip.Location = new System.Drawing.Point(0, 818);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1384, 22);
            this.statusStrip.TabIndex = 2;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1269, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMouse
            //
            this.lblMouse.AutoSize = false;
            this.lblMouse.Name = "lblMouse";
            this.lblMouse.Size = new System.Drawing.Size(100, 17);
            //
            // canvas
            //
            this.canvas.BackColor = System.Drawing.Color.White;
            this.canvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvas.Location = new System.Drawing.Point(360, 0);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(1024, 818);
            this.canvas.TabIndex = 1;
            this.canvas.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseDoubleClick);
            this.canvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseDown);
            this.canvas.MouseLeave += new System.EventHandler(this.canvas_MouseLeave);
            this.canvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseMove);
            this.canvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseUp);
            this.canvas.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseWheel);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 840);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(900, 760);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Voronoi cell of a site: the zone served by an antenna";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            this.grpSteps.ResumeLayout(false);
            this.grpDisplay.ResumeLayout(false);
            this.grpDisplay.PerformLayout();
            this.grpCell.ResumeLayout(false);
            this.grpCell.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSite)).EndInit();
            this.grpSites.ResumeLayout(false);
            this.grpSites.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCount)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.GroupBox grpSites;
        private System.Windows.Forms.Label lblScenario;
        private System.Windows.Forms.ComboBox cboScenario;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Label lblSeed;
        private System.Windows.Forms.NumericUpDown nudSeed;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox grpCell;
        private System.Windows.Forms.Label lblRun;
        private System.Windows.Forms.ComboBox cboRun;
        private System.Windows.Forms.Label lblSite;
        private System.Windows.Forms.NumericUpDown nudSite;
        private System.Windows.Forms.Label lblSitePoint;
        private System.Windows.Forms.GroupBox grpDisplay;
        private System.Windows.Forms.CheckBox chkDiagram;
        private System.Windows.Forms.CheckBox chkDisk;
        private System.Windows.Forms.CheckBox chkLabels;
        private System.Windows.Forms.CheckBox chkPopulation;
        private System.Windows.Forms.GroupBox grpSteps;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnResult;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Button btnCost;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblMouse;
        private CellCanvas canvas;
    }
}
