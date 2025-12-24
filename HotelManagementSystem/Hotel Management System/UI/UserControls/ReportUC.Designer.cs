
namespace Hotel_Management_System.UI.UserControls
{
    partial class ReportUC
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportUC));
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges5 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges6 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges7 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges8 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ReportUC_EmReportBtn = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.ReportUC_BookingsReBtn = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.ReportUC_ReservedRoomReBtn = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.ReportUC_CustomerReBtn = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(941, 499);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.reportViewer1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(941, 499);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.ReportUC_EmReportBtn);
            this.panel2.Controls.Add(this.ReportUC_BookingsReBtn);
            this.panel2.Controls.Add(this.ReportUC_ReservedRoomReBtn);
            this.panel2.Controls.Add(this.ReportUC_CustomerReBtn);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(661, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(277, 493);
            this.panel2.TabIndex = 1;
            // 
            // ReportUC_EmReportBtn
            // 
            this.ReportUC_EmReportBtn.AllowAnimations = true;
            this.ReportUC_EmReportBtn.AllowMouseEffects = true;
            this.ReportUC_EmReportBtn.AllowToggling = false;
            this.ReportUC_EmReportBtn.AnimationSpeed = 200;
            this.ReportUC_EmReportBtn.AutoGenerateColors = false;
            this.ReportUC_EmReportBtn.AutoRoundBorders = true;
            this.ReportUC_EmReportBtn.AutoSizeLeftIcon = true;
            this.ReportUC_EmReportBtn.AutoSizeRightIcon = true;
            this.ReportUC_EmReportBtn.BackColor = System.Drawing.Color.Transparent;
            this.ReportUC_EmReportBtn.BackColor1 = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_EmReportBtn.BackgroundImage")));
            this.ReportUC_EmReportBtn.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_EmReportBtn.ButtonText = "Employees Report";
            this.ReportUC_EmReportBtn.ButtonTextMarginLeft = 0;
            this.ReportUC_EmReportBtn.ColorContrastOnClick = 45;
            this.ReportUC_EmReportBtn.ColorContrastOnHover = 45;
            this.ReportUC_EmReportBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            borderEdges5.BottomLeft = true;
            borderEdges5.BottomRight = true;
            borderEdges5.TopLeft = true;
            borderEdges5.TopRight = true;
            this.ReportUC_EmReportBtn.CustomizableEdges = borderEdges5;
            this.ReportUC_EmReportBtn.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ReportUC_EmReportBtn.DisabledBorderColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.DisabledFillColor = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.DisabledForecolor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.ReportUC_EmReportBtn.Font = new System.Drawing.Font("Sitka Text", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReportUC_EmReportBtn.ForeColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReportUC_EmReportBtn.IconLeftCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_EmReportBtn.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.ReportUC_EmReportBtn.IconMarginLeft = 11;
            this.ReportUC_EmReportBtn.IconPadding = 12;
            this.ReportUC_EmReportBtn.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ReportUC_EmReportBtn.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_EmReportBtn.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.ReportUC_EmReportBtn.IconSize = 25;
            this.ReportUC_EmReportBtn.IdleBorderColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.IdleBorderRadius = 43;
            this.ReportUC_EmReportBtn.IdleBorderThickness = 1;
            this.ReportUC_EmReportBtn.IdleFillColor = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.IdleIconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_EmReportBtn.IdleIconLeftImage")));
            this.ReportUC_EmReportBtn.IdleIconRightImage = null;
            this.ReportUC_EmReportBtn.IndicateFocus = false;
            this.ReportUC_EmReportBtn.Location = new System.Drawing.Point(19, 69);
            this.ReportUC_EmReportBtn.Name = "ReportUC_EmReportBtn";
            this.ReportUC_EmReportBtn.OnDisabledState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.OnDisabledState.BorderRadius = 1;
            this.ReportUC_EmReportBtn.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_EmReportBtn.OnDisabledState.BorderThickness = 1;
            this.ReportUC_EmReportBtn.OnDisabledState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.OnDisabledState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.OnDisabledState.IconLeftImage = null;
            this.ReportUC_EmReportBtn.OnDisabledState.IconRightImage = null;
            this.ReportUC_EmReportBtn.onHoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            this.ReportUC_EmReportBtn.onHoverState.BorderRadius = 1;
            this.ReportUC_EmReportBtn.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_EmReportBtn.onHoverState.BorderThickness = 1;
            this.ReportUC_EmReportBtn.onHoverState.FillColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.onHoverState.ForeColor = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.onHoverState.IconLeftImage = null;
            this.ReportUC_EmReportBtn.onHoverState.IconRightImage = null;
            this.ReportUC_EmReportBtn.OnIdleState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.OnIdleState.BorderRadius = 1;
            this.ReportUC_EmReportBtn.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_EmReportBtn.OnIdleState.BorderThickness = 1;
            this.ReportUC_EmReportBtn.OnIdleState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.OnIdleState.IconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_EmReportBtn.OnIdleState.IconLeftImage")));
            this.ReportUC_EmReportBtn.OnIdleState.IconRightImage = null;
            this.ReportUC_EmReportBtn.OnPressedState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.OnPressedState.BorderRadius = 1;
            this.ReportUC_EmReportBtn.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_EmReportBtn.OnPressedState.BorderThickness = 1;
            this.ReportUC_EmReportBtn.OnPressedState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_EmReportBtn.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_EmReportBtn.OnPressedState.IconLeftImage = null;
            this.ReportUC_EmReportBtn.OnPressedState.IconRightImage = null;
            this.ReportUC_EmReportBtn.Size = new System.Drawing.Size(227, 45);
            this.ReportUC_EmReportBtn.TabIndex = 10;
            this.ReportUC_EmReportBtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ReportUC_EmReportBtn.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.ReportUC_EmReportBtn.TextMarginLeft = 0;
            this.ReportUC_EmReportBtn.TextPadding = new System.Windows.Forms.Padding(0);
            this.ReportUC_EmReportBtn.UseDefaultRadiusAndThickness = true;
            this.ReportUC_EmReportBtn.Click += new System.EventHandler(this.ReportUC_EmReportBtn_Click);
            // 
            // ReportUC_BookingsReBtn
            // 
            this.ReportUC_BookingsReBtn.AllowAnimations = true;
            this.ReportUC_BookingsReBtn.AllowMouseEffects = true;
            this.ReportUC_BookingsReBtn.AllowToggling = false;
            this.ReportUC_BookingsReBtn.AnimationSpeed = 200;
            this.ReportUC_BookingsReBtn.AutoGenerateColors = false;
            this.ReportUC_BookingsReBtn.AutoRoundBorders = true;
            this.ReportUC_BookingsReBtn.AutoSizeLeftIcon = true;
            this.ReportUC_BookingsReBtn.AutoSizeRightIcon = true;
            this.ReportUC_BookingsReBtn.BackColor = System.Drawing.Color.Transparent;
            this.ReportUC_BookingsReBtn.BackColor1 = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_BookingsReBtn.BackgroundImage")));
            this.ReportUC_BookingsReBtn.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_BookingsReBtn.ButtonText = "Bookings Report";
            this.ReportUC_BookingsReBtn.ButtonTextMarginLeft = 0;
            this.ReportUC_BookingsReBtn.ColorContrastOnClick = 45;
            this.ReportUC_BookingsReBtn.ColorContrastOnHover = 45;
            this.ReportUC_BookingsReBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            borderEdges6.BottomLeft = true;
            borderEdges6.BottomRight = true;
            borderEdges6.TopLeft = true;
            borderEdges6.TopRight = true;
            this.ReportUC_BookingsReBtn.CustomizableEdges = borderEdges6;
            this.ReportUC_BookingsReBtn.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ReportUC_BookingsReBtn.DisabledBorderColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.DisabledFillColor = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.DisabledForecolor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.ReportUC_BookingsReBtn.Font = new System.Drawing.Font("Sitka Text", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReportUC_BookingsReBtn.ForeColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReportUC_BookingsReBtn.IconLeftCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_BookingsReBtn.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.ReportUC_BookingsReBtn.IconMarginLeft = 11;
            this.ReportUC_BookingsReBtn.IconPadding = 12;
            this.ReportUC_BookingsReBtn.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ReportUC_BookingsReBtn.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_BookingsReBtn.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.ReportUC_BookingsReBtn.IconSize = 25;
            this.ReportUC_BookingsReBtn.IdleBorderColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.IdleBorderRadius = 41;
            this.ReportUC_BookingsReBtn.IdleBorderThickness = 1;
            this.ReportUC_BookingsReBtn.IdleFillColor = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.IdleIconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_BookingsReBtn.IdleIconLeftImage")));
            this.ReportUC_BookingsReBtn.IdleIconRightImage = null;
            this.ReportUC_BookingsReBtn.IndicateFocus = false;
            this.ReportUC_BookingsReBtn.Location = new System.Drawing.Point(19, 142);
            this.ReportUC_BookingsReBtn.Name = "ReportUC_BookingsReBtn";
            this.ReportUC_BookingsReBtn.OnDisabledState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.OnDisabledState.BorderRadius = 1;
            this.ReportUC_BookingsReBtn.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_BookingsReBtn.OnDisabledState.BorderThickness = 1;
            this.ReportUC_BookingsReBtn.OnDisabledState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.OnDisabledState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.OnDisabledState.IconLeftImage = null;
            this.ReportUC_BookingsReBtn.OnDisabledState.IconRightImage = null;
            this.ReportUC_BookingsReBtn.onHoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            this.ReportUC_BookingsReBtn.onHoverState.BorderRadius = 1;
            this.ReportUC_BookingsReBtn.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_BookingsReBtn.onHoverState.BorderThickness = 1;
            this.ReportUC_BookingsReBtn.onHoverState.FillColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.onHoverState.ForeColor = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.onHoverState.IconLeftImage = null;
            this.ReportUC_BookingsReBtn.onHoverState.IconRightImage = null;
            this.ReportUC_BookingsReBtn.OnIdleState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.OnIdleState.BorderRadius = 1;
            this.ReportUC_BookingsReBtn.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_BookingsReBtn.OnIdleState.BorderThickness = 1;
            this.ReportUC_BookingsReBtn.OnIdleState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.OnIdleState.IconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_BookingsReBtn.OnIdleState.IconLeftImage")));
            this.ReportUC_BookingsReBtn.OnIdleState.IconRightImage = null;
            this.ReportUC_BookingsReBtn.OnPressedState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.OnPressedState.BorderRadius = 1;
            this.ReportUC_BookingsReBtn.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_BookingsReBtn.OnPressedState.BorderThickness = 1;
            this.ReportUC_BookingsReBtn.OnPressedState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_BookingsReBtn.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_BookingsReBtn.OnPressedState.IconLeftImage = null;
            this.ReportUC_BookingsReBtn.OnPressedState.IconRightImage = null;
            this.ReportUC_BookingsReBtn.Size = new System.Drawing.Size(227, 43);
            this.ReportUC_BookingsReBtn.TabIndex = 9;
            this.ReportUC_BookingsReBtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ReportUC_BookingsReBtn.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.ReportUC_BookingsReBtn.TextMarginLeft = 0;
            this.ReportUC_BookingsReBtn.TextPadding = new System.Windows.Forms.Padding(0);
            this.ReportUC_BookingsReBtn.UseDefaultRadiusAndThickness = true;
            this.ReportUC_BookingsReBtn.Click += new System.EventHandler(this.ReportUC_BookingsReBtn_Click);
            // 
            // ReportUC_ReservedRoomReBtn
            // 
            this.ReportUC_ReservedRoomReBtn.AllowAnimations = true;
            this.ReportUC_ReservedRoomReBtn.AllowMouseEffects = true;
            this.ReportUC_ReservedRoomReBtn.AllowToggling = false;
            this.ReportUC_ReservedRoomReBtn.AnimationSpeed = 200;
            this.ReportUC_ReservedRoomReBtn.AutoGenerateColors = false;
            this.ReportUC_ReservedRoomReBtn.AutoRoundBorders = true;
            this.ReportUC_ReservedRoomReBtn.AutoSizeLeftIcon = true;
            this.ReportUC_ReservedRoomReBtn.AutoSizeRightIcon = true;
            this.ReportUC_ReservedRoomReBtn.BackColor = System.Drawing.Color.Transparent;
            this.ReportUC_ReservedRoomReBtn.BackColor1 = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_ReservedRoomReBtn.BackgroundImage")));
            this.ReportUC_ReservedRoomReBtn.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_ReservedRoomReBtn.ButtonText = "Reserved Rooms";
            this.ReportUC_ReservedRoomReBtn.ButtonTextMarginLeft = 0;
            this.ReportUC_ReservedRoomReBtn.ColorContrastOnClick = 45;
            this.ReportUC_ReservedRoomReBtn.ColorContrastOnHover = 45;
            this.ReportUC_ReservedRoomReBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            borderEdges7.BottomLeft = true;
            borderEdges7.BottomRight = true;
            borderEdges7.TopLeft = true;
            borderEdges7.TopRight = true;
            this.ReportUC_ReservedRoomReBtn.CustomizableEdges = borderEdges7;
            this.ReportUC_ReservedRoomReBtn.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ReportUC_ReservedRoomReBtn.DisabledBorderColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.DisabledFillColor = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.DisabledForecolor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.ReportUC_ReservedRoomReBtn.Font = new System.Drawing.Font("Sitka Text", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReportUC_ReservedRoomReBtn.ForeColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReportUC_ReservedRoomReBtn.IconLeftCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_ReservedRoomReBtn.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.ReportUC_ReservedRoomReBtn.IconMarginLeft = 11;
            this.ReportUC_ReservedRoomReBtn.IconPadding = 12;
            this.ReportUC_ReservedRoomReBtn.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ReportUC_ReservedRoomReBtn.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_ReservedRoomReBtn.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.ReportUC_ReservedRoomReBtn.IconSize = 25;
            this.ReportUC_ReservedRoomReBtn.IdleBorderColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.IdleBorderRadius = 40;
            this.ReportUC_ReservedRoomReBtn.IdleBorderThickness = 1;
            this.ReportUC_ReservedRoomReBtn.IdleFillColor = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.IdleIconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_ReservedRoomReBtn.IdleIconLeftImage")));
            this.ReportUC_ReservedRoomReBtn.IdleIconRightImage = null;
            this.ReportUC_ReservedRoomReBtn.IndicateFocus = false;
            this.ReportUC_ReservedRoomReBtn.Location = new System.Drawing.Point(19, 278);
            this.ReportUC_ReservedRoomReBtn.Name = "ReportUC_ReservedRoomReBtn";
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.BorderRadius = 1;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.BorderThickness = 1;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.IconLeftImage = null;
            this.ReportUC_ReservedRoomReBtn.OnDisabledState.IconRightImage = null;
            this.ReportUC_ReservedRoomReBtn.onHoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            this.ReportUC_ReservedRoomReBtn.onHoverState.BorderRadius = 1;
            this.ReportUC_ReservedRoomReBtn.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_ReservedRoomReBtn.onHoverState.BorderThickness = 1;
            this.ReportUC_ReservedRoomReBtn.onHoverState.FillColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.onHoverState.ForeColor = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.onHoverState.IconLeftImage = null;
            this.ReportUC_ReservedRoomReBtn.onHoverState.IconRightImage = null;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.BorderRadius = 1;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.BorderThickness = 1;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.OnIdleState.IconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_ReservedRoomReBtn.OnIdleState.IconLeftImage")));
            this.ReportUC_ReservedRoomReBtn.OnIdleState.IconRightImage = null;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.BorderRadius = 1;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.BorderThickness = 1;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.IconLeftImage = null;
            this.ReportUC_ReservedRoomReBtn.OnPressedState.IconRightImage = null;
            this.ReportUC_ReservedRoomReBtn.Size = new System.Drawing.Size(227, 42);
            this.ReportUC_ReservedRoomReBtn.TabIndex = 8;
            this.ReportUC_ReservedRoomReBtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ReportUC_ReservedRoomReBtn.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.ReportUC_ReservedRoomReBtn.TextMarginLeft = 0;
            this.ReportUC_ReservedRoomReBtn.TextPadding = new System.Windows.Forms.Padding(0);
            this.ReportUC_ReservedRoomReBtn.UseDefaultRadiusAndThickness = true;
            this.ReportUC_ReservedRoomReBtn.Click += new System.EventHandler(this.ReportUC_ReservedRoomReBtn_Click);
            // 
            // ReportUC_CustomerReBtn
            // 
            this.ReportUC_CustomerReBtn.AllowAnimations = true;
            this.ReportUC_CustomerReBtn.AllowMouseEffects = true;
            this.ReportUC_CustomerReBtn.AllowToggling = false;
            this.ReportUC_CustomerReBtn.AnimationSpeed = 200;
            this.ReportUC_CustomerReBtn.AutoGenerateColors = false;
            this.ReportUC_CustomerReBtn.AutoRoundBorders = true;
            this.ReportUC_CustomerReBtn.AutoSizeLeftIcon = true;
            this.ReportUC_CustomerReBtn.AutoSizeRightIcon = true;
            this.ReportUC_CustomerReBtn.BackColor = System.Drawing.Color.Transparent;
            this.ReportUC_CustomerReBtn.BackColor1 = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_CustomerReBtn.BackgroundImage")));
            this.ReportUC_CustomerReBtn.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_CustomerReBtn.ButtonText = "Customers Report";
            this.ReportUC_CustomerReBtn.ButtonTextMarginLeft = 0;
            this.ReportUC_CustomerReBtn.ColorContrastOnClick = 45;
            this.ReportUC_CustomerReBtn.ColorContrastOnHover = 45;
            this.ReportUC_CustomerReBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            borderEdges8.BottomLeft = true;
            borderEdges8.BottomRight = true;
            borderEdges8.TopLeft = true;
            borderEdges8.TopRight = true;
            this.ReportUC_CustomerReBtn.CustomizableEdges = borderEdges8;
            this.ReportUC_CustomerReBtn.DialogResult = System.Windows.Forms.DialogResult.None;
            this.ReportUC_CustomerReBtn.DisabledBorderColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.DisabledFillColor = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.DisabledForecolor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.ReportUC_CustomerReBtn.Font = new System.Drawing.Font("Sitka Text", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReportUC_CustomerReBtn.ForeColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ReportUC_CustomerReBtn.IconLeftCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_CustomerReBtn.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.ReportUC_CustomerReBtn.IconMarginLeft = 11;
            this.ReportUC_CustomerReBtn.IconPadding = 12;
            this.ReportUC_CustomerReBtn.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ReportUC_CustomerReBtn.IconRightCursor = System.Windows.Forms.Cursors.Hand;
            this.ReportUC_CustomerReBtn.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.ReportUC_CustomerReBtn.IconSize = 25;
            this.ReportUC_CustomerReBtn.IdleBorderColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.IdleBorderRadius = 44;
            this.ReportUC_CustomerReBtn.IdleBorderThickness = 1;
            this.ReportUC_CustomerReBtn.IdleFillColor = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.IdleIconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_CustomerReBtn.IdleIconLeftImage")));
            this.ReportUC_CustomerReBtn.IdleIconRightImage = null;
            this.ReportUC_CustomerReBtn.IndicateFocus = false;
            this.ReportUC_CustomerReBtn.Location = new System.Drawing.Point(19, 204);
            this.ReportUC_CustomerReBtn.Name = "ReportUC_CustomerReBtn";
            this.ReportUC_CustomerReBtn.OnDisabledState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.OnDisabledState.BorderRadius = 1;
            this.ReportUC_CustomerReBtn.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_CustomerReBtn.OnDisabledState.BorderThickness = 1;
            this.ReportUC_CustomerReBtn.OnDisabledState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.OnDisabledState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.OnDisabledState.IconLeftImage = null;
            this.ReportUC_CustomerReBtn.OnDisabledState.IconRightImage = null;
            this.ReportUC_CustomerReBtn.onHoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(181)))), ((int)(((byte)(255)))));
            this.ReportUC_CustomerReBtn.onHoverState.BorderRadius = 1;
            this.ReportUC_CustomerReBtn.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_CustomerReBtn.onHoverState.BorderThickness = 1;
            this.ReportUC_CustomerReBtn.onHoverState.FillColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.onHoverState.ForeColor = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.onHoverState.IconLeftImage = null;
            this.ReportUC_CustomerReBtn.onHoverState.IconRightImage = null;
            this.ReportUC_CustomerReBtn.OnIdleState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.OnIdleState.BorderRadius = 1;
            this.ReportUC_CustomerReBtn.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_CustomerReBtn.OnIdleState.BorderThickness = 1;
            this.ReportUC_CustomerReBtn.OnIdleState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.OnIdleState.IconLeftImage = ((System.Drawing.Image)(resources.GetObject("ReportUC_CustomerReBtn.OnIdleState.IconLeftImage")));
            this.ReportUC_CustomerReBtn.OnIdleState.IconRightImage = null;
            this.ReportUC_CustomerReBtn.OnPressedState.BorderColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.OnPressedState.BorderRadius = 1;
            this.ReportUC_CustomerReBtn.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.ReportUC_CustomerReBtn.OnPressedState.BorderThickness = 1;
            this.ReportUC_CustomerReBtn.OnPressedState.FillColor = System.Drawing.Color.Navy;
            this.ReportUC_CustomerReBtn.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.ReportUC_CustomerReBtn.OnPressedState.IconLeftImage = null;
            this.ReportUC_CustomerReBtn.OnPressedState.IconRightImage = null;
            this.ReportUC_CustomerReBtn.Size = new System.Drawing.Size(227, 46);
            this.ReportUC_CustomerReBtn.TabIndex = 6;
            this.ReportUC_CustomerReBtn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ReportUC_CustomerReBtn.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.ReportUC_CustomerReBtn.TextMarginLeft = 0;
            this.ReportUC_CustomerReBtn.TextPadding = new System.Windows.Forms.Padding(0);
            this.ReportUC_CustomerReBtn.UseDefaultRadiusAndThickness = true;
            this.ReportUC_CustomerReBtn.Click += new System.EventHandler(this.ReportUC_CustomerReBtn_Click);
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.Location = new System.Drawing.Point(3, 3);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(652, 493);
            this.reportViewer1.TabIndex = 2;
            // 
            // ReportUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ReportUC";
            this.Size = new System.Drawing.Size(941, 499);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton ReportUC_EmReportBtn;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton ReportUC_BookingsReBtn;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton ReportUC_ReservedRoomReBtn;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton ReportUC_CustomerReBtn;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}
