namespace Library_MS_GP_6.Forms
{
    partial class UC_Circulation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabBorrow = new System.Windows.Forms.TabPage();
            this.panelBorrowForm = new System.Windows.Forms.Panel();
            this.btnConfirmBorrow = new System.Windows.Forms.Button();
            this.groupDates = new System.Windows.Forms.GroupBox();
            this.dtpDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblDueDate = new System.Windows.Forms.Label();
            this.dtpBorrowDate = new System.Windows.Forms.DateTimePicker();
            this.lblBorrowDate = new System.Windows.Forms.Label();
            this.groupBook = new System.Windows.Forms.GroupBox();
            this.lblAvailability = new System.Windows.Forms.Label();
            this.txtBookInfo = new System.Windows.Forms.TextBox();
            this.lblBookInfo = new System.Windows.Forms.Label();
            this.cmbBook = new System.Windows.Forms.ComboBox();
            this.lblSelectBook = new System.Windows.Forms.Label();
            this.groupMember = new System.Windows.Forms.GroupBox();
            this.txtMemberInfo = new System.Windows.Forms.TextBox();
            this.lblMemberInfo = new System.Windows.Forms.Label();
            this.cmbMember = new System.Windows.Forms.ComboBox();
            this.lblSelectMember = new System.Windows.Forms.Label();
            this.tabReturn = new System.Windows.Forms.TabPage();
            this.panelReturnForm = new System.Windows.Forms.Panel();
            this.btnConfirmReturn = new System.Windows.Forms.Button();
            this.groupReturnInfo = new System.Windows.Forms.GroupBox();
            this.lblDaysInfo = new System.Windows.Forms.Label();
            this.lblReturnStatus = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.lblReturnDateLabel = new System.Windows.Forms.Label();
            this.txtReturnDueDate = new System.Windows.Forms.TextBox();
            this.lblReturnDue = new System.Windows.Forms.Label();
            this.txtReturnBorrowDate = new System.Windows.Forms.TextBox();
            this.lblReturnBorrowed = new System.Windows.Forms.Label();
            this.txtReturnBookTitle = new System.Windows.Forms.TextBox();
            this.lblReturnTitle = new System.Windows.Forms.Label();
            this.cmbReturnMember = new System.Windows.Forms.ComboBox();
            this.lblReturnSelectMember = new System.Windows.Forms.Label();
            this.panelBorrowsList = new System.Windows.Forms.Panel();
            this.dgvActiveBorrows = new System.Windows.Forms.DataGridView();
            this.lblActiveBorrowsHeader = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabBorrow.SuspendLayout();
            this.panelBorrowForm.SuspendLayout();
            this.groupDates.SuspendLayout();
            this.groupBook.SuspendLayout();
            this.groupMember.SuspendLayout();
            this.tabReturn.SuspendLayout();
            this.panelReturnForm.SuspendLayout();
            this.groupReturnInfo.SuspendLayout();
            this.panelBorrowsList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveBorrows)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabBorrow);
            this.tabControl.Controls.Add(this.tabReturn);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(20, 5);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(940, 340);
            this.tabControl.TabIndex = 0;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // tabBorrow
            // 
            this.tabBorrow.BackColor = System.Drawing.Color.White;
            this.tabBorrow.Controls.Add(this.panelBorrowForm);
            this.tabBorrow.Location = new System.Drawing.Point(4, 31);
            this.tabBorrow.Name = "tabBorrow";
            this.tabBorrow.Padding = new System.Windows.Forms.Padding(15);
            this.tabBorrow.Size = new System.Drawing.Size(932, 305);
            this.tabBorrow.TabIndex = 0;
            this.tabBorrow.Text = "📖 Borrow Book";
            // 
            // panelBorrowForm
            // 
            this.panelBorrowForm.Controls.Add(this.btnConfirmBorrow);
            this.panelBorrowForm.Controls.Add(this.groupDates);
            this.panelBorrowForm.Controls.Add(this.groupBook);
            this.panelBorrowForm.Controls.Add(this.groupMember);
            this.panelBorrowForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBorrowForm.Location = new System.Drawing.Point(15, 15);
            this.panelBorrowForm.Name = "panelBorrowForm";
            this.panelBorrowForm.Size = new System.Drawing.Size(902, 275);
            this.panelBorrowForm.TabIndex = 0;
            // 
            // btnConfirmBorrow
            // 
            this.btnConfirmBorrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnConfirmBorrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmBorrow.FlatAppearance.BorderSize = 0;
            this.btnConfirmBorrow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmBorrow.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.btnConfirmBorrow.ForeColor = System.Drawing.Color.White;
            this.btnConfirmBorrow.Location = new System.Drawing.Point(620, 220);
            this.btnConfirmBorrow.Name = "btnConfirmBorrow";
            this.btnConfirmBorrow.Size = new System.Drawing.Size(270, 45);
            this.btnConfirmBorrow.TabIndex = 3;
            this.btnConfirmBorrow.Text = "✓ CONFIRM BORROW";
            this.btnConfirmBorrow.UseVisualStyleBackColor = false;
            this.btnConfirmBorrow.Click += new System.EventHandler(this.btnConfirmBorrow_Click);
            // 
            // groupDates
            // 
            this.groupDates.Controls.Add(this.dtpDueDate);
            this.groupDates.Controls.Add(this.lblDueDate);
            this.groupDates.Controls.Add(this.dtpBorrowDate);
            this.groupDates.Controls.Add(this.lblBorrowDate);
            this.groupDates.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupDates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.groupDates.Location = new System.Drawing.Point(620, 5);
            this.groupDates.Name = "groupDates";
            this.groupDates.Padding = new System.Windows.Forms.Padding(15);
            this.groupDates.Size = new System.Drawing.Size(270, 200);
            this.groupDates.TabIndex = 2;
            this.groupDates.TabStop = false;
            this.groupDates.Text = "STEP 3: DATES";
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDueDate.Location = new System.Drawing.Point(18, 150);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Size = new System.Drawing.Size(234, 25);
            this.dtpDueDate.TabIndex = 3;
            // 
            // lblDueDate
            // 
            this.lblDueDate.AutoSize = true;
            this.lblDueDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDueDate.Location = new System.Drawing.Point(18, 125);
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.Size = new System.Drawing.Size(55, 15);
            this.lblDueDate.TabIndex = 2;
            this.lblDueDate.Text = "Due Date";
            // 
            // dtpBorrowDate
            // 
            this.dtpBorrowDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBorrowDate.Location = new System.Drawing.Point(18, 70);
            this.dtpBorrowDate.Name = "dtpBorrowDate";
            this.dtpBorrowDate.Size = new System.Drawing.Size(234, 25);
            this.dtpBorrowDate.TabIndex = 1;
            // 
            // lblBorrowDate
            // 
            this.lblBorrowDate.AutoSize = true;
            this.lblBorrowDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBorrowDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblBorrowDate.Location = new System.Drawing.Point(18, 45);
            this.lblBorrowDate.Name = "lblBorrowDate";
            this.lblBorrowDate.Size = new System.Drawing.Size(72, 15);
            this.lblBorrowDate.TabIndex = 0;
            this.lblBorrowDate.Text = "Borrow Date";
            // 
            // groupBook
            // 
            this.groupBook.Controls.Add(this.lblAvailability);
            this.groupBook.Controls.Add(this.txtBookInfo);
            this.groupBook.Controls.Add(this.lblBookInfo);
            this.groupBook.Controls.Add(this.cmbBook);
            this.groupBook.Controls.Add(this.lblSelectBook);
            this.groupBook.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupBook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.groupBook.Location = new System.Drawing.Point(310, 5);
            this.groupBook.Name = "groupBook";
            this.groupBook.Padding = new System.Windows.Forms.Padding(15);
            this.groupBook.Size = new System.Drawing.Size(300, 200);
            this.groupBook.TabIndex = 1;
            this.groupBook.TabStop = false;
            this.groupBook.Text = "STEP 2: WHICH BOOK?";
            // 
            // lblAvailability
            // 
            this.lblAvailability.AutoSize = true;
            this.lblAvailability.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblAvailability.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblAvailability.Location = new System.Drawing.Point(18, 175);
            this.lblAvailability.Name = "lblAvailability";
            this.lblAvailability.Size = new System.Drawing.Size(0, 15);
            this.lblAvailability.TabIndex = 5;
            // 
            // txtBookInfo
            // 
            this.txtBookInfo.BackColor = System.Drawing.Color.White;
            this.txtBookInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBookInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtBookInfo.Location = new System.Drawing.Point(18, 140);
            this.txtBookInfo.Name = "txtBookInfo";
            this.txtBookInfo.ReadOnly = true;
            this.txtBookInfo.Size = new System.Drawing.Size(264, 25);
            this.txtBookInfo.TabIndex = 4;
            // 
            // lblBookInfo
            // 
            this.lblBookInfo.AutoSize = true;
            this.lblBookInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBookInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblBookInfo.Location = new System.Drawing.Point(18, 115);
            this.lblBookInfo.Name = "lblBookInfo";
            this.lblBookInfo.Size = new System.Drawing.Size(80, 15);
            this.lblBookInfo.TabIndex = 3;
            this.lblBookInfo.Text = "Availability";
            // 
            // cmbBook
            // 
            this.cmbBook.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBook.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbBook.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBook.FormattingEnabled = true;
            this.cmbBook.Location = new System.Drawing.Point(18, 70);
            this.cmbBook.Name = "cmbBook";
            this.cmbBook.Size = new System.Drawing.Size(264, 25);
            this.cmbBook.TabIndex = 1;
            this.cmbBook.SelectedIndexChanged += new System.EventHandler(this.cmbBook_SelectedIndexChanged);
            // 
            // lblSelectBook
            // 
            this.lblSelectBook.AutoSize = true;
            this.lblSelectBook.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectBook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSelectBook.Location = new System.Drawing.Point(18, 45);
            this.lblSelectBook.Name = "lblSelectBook";
            this.lblSelectBook.Size = new System.Drawing.Size(136, 15);
            this.lblSelectBook.TabIndex = 0;
            this.lblSelectBook.Text = "Select Book (type to filter)";
            // 
            // groupMember
            // 
            this.groupMember.Controls.Add(this.txtMemberInfo);
            this.groupMember.Controls.Add(this.lblMemberInfo);
            this.groupMember.Controls.Add(this.cmbMember);
            this.groupMember.Controls.Add(this.lblSelectMember);
            this.groupMember.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.groupMember.Location = new System.Drawing.Point(0, 5);
            this.groupMember.Name = "groupMember";
            this.groupMember.Padding = new System.Windows.Forms.Padding(15);
            this.groupMember.Size = new System.Drawing.Size(300, 200);
            this.groupMember.TabIndex = 0;
            this.groupMember.TabStop = false;
            this.groupMember.Text = "STEP 1: WHO IS BORROWING?";
            // 
            // txtMemberInfo
            // 
            this.txtMemberInfo.BackColor = System.Drawing.Color.White;
            this.txtMemberInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMemberInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtMemberInfo.Location = new System.Drawing.Point(18, 140);
            this.txtMemberInfo.Name = "txtMemberInfo";
            this.txtMemberInfo.ReadOnly = true;
            this.txtMemberInfo.Size = new System.Drawing.Size(264, 25);
            this.txtMemberInfo.TabIndex = 4;
            // 
            // lblMemberInfo
            // 
            this.lblMemberInfo.AutoSize = true;
            this.lblMemberInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMemberInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMemberInfo.Location = new System.Drawing.Point(18, 115);
            this.lblMemberInfo.Name = "lblMemberInfo";
            this.lblMemberInfo.Size = new System.Drawing.Size(100, 15);
            this.lblMemberInfo.TabIndex = 3;
            this.lblMemberInfo.Text = "Member Email";
            // 
            // cmbMember
            // 
            this.cmbMember.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMember.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbMember.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMember.FormattingEnabled = true;
            this.cmbMember.Location = new System.Drawing.Point(18, 70);
            this.cmbMember.Name = "cmbMember";
            this.cmbMember.Size = new System.Drawing.Size(264, 25);
            this.cmbMember.TabIndex = 1;
            this.cmbMember.SelectedIndexChanged += new System.EventHandler(this.cmbMember_SelectedIndexChanged);
            // 
            // lblSelectMember
            // 
            this.lblSelectMember.AutoSize = true;
            this.lblSelectMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSelectMember.Location = new System.Drawing.Point(18, 45);
            this.lblSelectMember.Name = "lblSelectMember";
            this.lblSelectMember.Size = new System.Drawing.Size(157, 15);
            this.lblSelectMember.TabIndex = 0;
            this.lblSelectMember.Text = "Select Member (type to filter)";
            // 
            // tabReturn
            // 
            this.tabReturn.BackColor = System.Drawing.Color.White;
            this.tabReturn.Controls.Add(this.panelReturnForm);
            this.tabReturn.Location = new System.Drawing.Point(4, 31);
            this.tabReturn.Name = "tabReturn";
            this.tabReturn.Padding = new System.Windows.Forms.Padding(15);
            this.tabReturn.Size = new System.Drawing.Size(932, 305);
            this.tabReturn.TabIndex = 1;
            this.tabReturn.Text = "📤 Return Book";
            // 
            // panelReturnForm
            // 
            this.panelReturnForm.Controls.Add(this.btnConfirmReturn);
            this.panelReturnForm.Controls.Add(this.groupReturnInfo);
            this.panelReturnForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReturnForm.Location = new System.Drawing.Point(15, 15);
            this.panelReturnForm.Name = "panelReturnForm";
            this.panelReturnForm.Size = new System.Drawing.Size(902, 275);
            this.panelReturnForm.TabIndex = 0;
            // 
            // btnConfirmReturn
            // 
            this.btnConfirmReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnConfirmReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmReturn.FlatAppearance.BorderSize = 0;
            this.btnConfirmReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmReturn.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.btnConfirmReturn.ForeColor = System.Drawing.Color.White;
            this.btnConfirmReturn.Location = new System.Drawing.Point(610, 220);
            this.btnConfirmReturn.Name = "btnConfirmReturn";
            this.btnConfirmReturn.Size = new System.Drawing.Size(270, 45);
            this.btnConfirmReturn.TabIndex = 1;
            this.btnConfirmReturn.Text = "✓ CONFIRM RETURN";
            this.btnConfirmReturn.UseVisualStyleBackColor = false;
            this.btnConfirmReturn.Click += new System.EventHandler(this.btnConfirmReturn_Click);
            // 
            // groupReturnInfo
            // 
            this.groupReturnInfo.Controls.Add(this.lblDaysInfo);
            this.groupReturnInfo.Controls.Add(this.lblReturnStatus);
            this.groupReturnInfo.Controls.Add(this.dtpReturnDate);
            this.groupReturnInfo.Controls.Add(this.lblReturnDateLabel);
            this.groupReturnInfo.Controls.Add(this.txtReturnDueDate);
            this.groupReturnInfo.Controls.Add(this.lblReturnDue);
            this.groupReturnInfo.Controls.Add(this.txtReturnBorrowDate);
            this.groupReturnInfo.Controls.Add(this.lblReturnBorrowed);
            this.groupReturnInfo.Controls.Add(this.txtReturnBookTitle);
            this.groupReturnInfo.Controls.Add(this.lblReturnTitle);
            this.groupReturnInfo.Controls.Add(this.cmbReturnMember);
            this.groupReturnInfo.Controls.Add(this.lblReturnSelectMember);
            this.groupReturnInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.groupReturnInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.groupReturnInfo.Location = new System.Drawing.Point(0, 5);
            this.groupReturnInfo.Name = "groupReturnInfo";
            this.groupReturnInfo.Padding = new System.Windows.Forms.Padding(15);
            this.groupReturnInfo.Size = new System.Drawing.Size(880, 200);
            this.groupReturnInfo.TabIndex = 0;
            this.groupReturnInfo.TabStop = false;
            this.groupReturnInfo.Text = "SELECT BORROW TO RETURN";
            // 
            // lblDaysInfo
            // 
            this.lblDaysInfo.AutoSize = true;
            this.lblDaysInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDaysInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDaysInfo.Location = new System.Drawing.Point(720, 100);
            this.lblDaysInfo.Name = "lblDaysInfo";
            this.lblDaysInfo.Size = new System.Drawing.Size(0, 15);
            this.lblDaysInfo.TabIndex = 14;
            // 
            // lblReturnStatus
            // 
            this.lblReturnStatus.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblReturnStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblReturnStatus.Location = new System.Drawing.Point(720, 50);
            this.lblReturnStatus.Name = "lblReturnStatus";
            this.lblReturnStatus.Size = new System.Drawing.Size(140, 40);
            this.lblReturnStatus.TabIndex = 13;
            this.lblReturnStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReturnDate.Location = new System.Drawing.Point(720, 155);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(140, 25);
            this.dtpReturnDate.TabIndex = 12;
            // 
            // lblReturnDateLabel
            // 
            this.lblReturnDateLabel.AutoSize = true;
            this.lblReturnDateLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnDateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblReturnDateLabel.Location = new System.Drawing.Point(720, 130);
            this.lblReturnDateLabel.Name = "lblReturnDateLabel";
            this.lblReturnDateLabel.Size = new System.Drawing.Size(72, 15);
            this.lblReturnDateLabel.TabIndex = 11;
            this.lblReturnDateLabel.Text = "Return Date";
            // 
            // txtReturnDueDate
            // 
            this.txtReturnDueDate.BackColor = System.Drawing.Color.White;
            this.txtReturnDueDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReturnDueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtReturnDueDate.Location = new System.Drawing.Point(550, 155);
            this.txtReturnDueDate.Name = "txtReturnDueDate";
            this.txtReturnDueDate.ReadOnly = true;
            this.txtReturnDueDate.Size = new System.Drawing.Size(150, 25);
            this.txtReturnDueDate.TabIndex = 10;
            // 
            // lblReturnDue
            // 
            this.lblReturnDue.AutoSize = true;
            this.lblReturnDue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnDue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblReturnDue.Location = new System.Drawing.Point(550, 130);
            this.lblReturnDue.Name = "lblReturnDue";
            this.lblReturnDue.Size = new System.Drawing.Size(55, 15);
            this.lblReturnDue.TabIndex = 9;
            this.lblReturnDue.Text = "Due Date";
            // 
            // txtReturnBorrowDate
            // 
            this.txtReturnBorrowDate.BackColor = System.Drawing.Color.White;
            this.txtReturnBorrowDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReturnBorrowDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtReturnBorrowDate.Location = new System.Drawing.Point(380, 155);
            this.txtReturnBorrowDate.Name = "txtReturnBorrowDate";
            this.txtReturnBorrowDate.ReadOnly = true;
            this.txtReturnBorrowDate.Size = new System.Drawing.Size(150, 25);
            this.txtReturnBorrowDate.TabIndex = 8;
            // 
            // lblReturnBorrowed
            // 
            this.lblReturnBorrowed.AutoSize = true;
            this.lblReturnBorrowed.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnBorrowed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblReturnBorrowed.Location = new System.Drawing.Point(380, 130);
            this.lblReturnBorrowed.Name = "lblReturnBorrowed";
            this.lblReturnBorrowed.Size = new System.Drawing.Size(72, 15);
            this.lblReturnBorrowed.TabIndex = 7;
            this.lblReturnBorrowed.Text = "Borrow Date";
            // 
            // txtReturnBookTitle
            // 
            this.txtReturnBookTitle.BackColor = System.Drawing.Color.White;
            this.txtReturnBookTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReturnBookTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtReturnBookTitle.Location = new System.Drawing.Point(18, 155);
            this.txtReturnBookTitle.Name = "txtReturnBookTitle";
            this.txtReturnBookTitle.ReadOnly = true;
            this.txtReturnBookTitle.Size = new System.Drawing.Size(340, 25);
            this.txtReturnBookTitle.TabIndex = 6;
            // 
            // lblReturnTitle
            // 
            this.lblReturnTitle.AutoSize = true;
            this.lblReturnTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblReturnTitle.Location = new System.Drawing.Point(18, 130);
            this.lblReturnTitle.Name = "lblReturnTitle";
            this.lblReturnTitle.Size = new System.Drawing.Size(60, 15);
            this.lblReturnTitle.TabIndex = 5;
            this.lblReturnTitle.Text = "Book Title";
            // 
            // cmbReturnMember
            // 
            this.cmbReturnMember.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReturnMember.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReturnMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cmbReturnMember.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReturnMember.FormattingEnabled = true;
            this.cmbReturnMember.Location = new System.Drawing.Point(18, 70);
            this.cmbReturnMember.Name = "cmbReturnMember";
            this.cmbReturnMember.Size = new System.Drawing.Size(500, 25);
            this.cmbReturnMember.TabIndex = 1;
            this.cmbReturnMember.SelectedIndexChanged += new System.EventHandler(this.cmbReturnMember_SelectedIndexChanged);
            // 
            // lblReturnSelectMember
            // 
            this.lblReturnSelectMember.AutoSize = true;
            this.lblReturnSelectMember.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblReturnSelectMember.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblReturnSelectMember.Location = new System.Drawing.Point(18, 45);
            this.lblReturnSelectMember.Name = "lblReturnSelectMember";
            this.lblReturnSelectMember.Size = new System.Drawing.Size(227, 15);
            this.lblReturnSelectMember.TabIndex = 0;
            this.lblReturnSelectMember.Text = "Select Member with Active Borrow (type to filter)";
            // 
            // panelBorrowsList
            // 
            this.panelBorrowsList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBorrowsList.BackColor = System.Drawing.Color.White;
            this.panelBorrowsList.Controls.Add(this.dgvActiveBorrows);
            this.panelBorrowsList.Controls.Add(this.lblActiveBorrowsHeader);
            this.panelBorrowsList.Location = new System.Drawing.Point(0, 350);
            this.panelBorrowsList.Name = "panelBorrowsList";
            this.panelBorrowsList.Padding = new System.Windows.Forms.Padding(15);
            this.panelBorrowsList.Size = new System.Drawing.Size(940, 240);
            this.panelBorrowsList.TabIndex = 1;
            // 
            // dgvActiveBorrows
            // 
            this.dgvActiveBorrows.AllowUserToAddRows = false;
            this.dgvActiveBorrows.AllowUserToDeleteRows = false;
            this.dgvActiveBorrows.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActiveBorrows.BackgroundColor = System.Drawing.Color.White;
            this.dgvActiveBorrows.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActiveBorrows.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvActiveBorrows.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvActiveBorrows.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvActiveBorrows.ColumnHeadersHeight = 35;
            this.dgvActiveBorrows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActiveBorrows.EnableHeadersVisualStyles = false;
            this.dgvActiveBorrows.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvActiveBorrows.Location = new System.Drawing.Point(15, 50);
            this.dgvActiveBorrows.Name = "dgvActiveBorrows";
            this.dgvActiveBorrows.ReadOnly = true;
            this.dgvActiveBorrows.RowHeadersVisible = false;
            this.dgvActiveBorrows.RowTemplate.Height = 30;
            this.dgvActiveBorrows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveBorrows.Size = new System.Drawing.Size(910, 175);
            this.dgvActiveBorrows.TabIndex = 1;
            // 
            // lblActiveBorrowsHeader
            // 
            this.lblActiveBorrowsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActiveBorrowsHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblActiveBorrowsHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblActiveBorrowsHeader.Location = new System.Drawing.Point(15, 15);
            this.lblActiveBorrowsHeader.Name = "lblActiveBorrowsHeader";
            this.lblActiveBorrowsHeader.Size = new System.Drawing.Size(910, 35);
            this.lblActiveBorrowsHeader.TabIndex = 0;
            this.lblActiveBorrowsHeader.Text = "📋 Active Borrows";
            this.lblActiveBorrowsHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UC_Circulation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.panelBorrowsList);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UC_Circulation";
            this.Size = new System.Drawing.Size(940, 590);
            this.tabControl.ResumeLayout(false);
            this.tabBorrow.ResumeLayout(false);
            this.panelBorrowForm.ResumeLayout(false);
            this.groupDates.ResumeLayout(false);
            this.groupDates.PerformLayout();
            this.groupBook.ResumeLayout(false);
            this.groupBook.PerformLayout();
            this.groupMember.ResumeLayout(false);
            this.groupMember.PerformLayout();
            this.tabReturn.ResumeLayout(false);
            this.panelReturnForm.ResumeLayout(false);
            this.groupReturnInfo.ResumeLayout(false);
            this.groupReturnInfo.PerformLayout();
            this.panelBorrowsList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveBorrows)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabBorrow;
        private System.Windows.Forms.TabPage tabReturn;
        private System.Windows.Forms.Panel panelBorrowForm;
        private System.Windows.Forms.GroupBox groupMember;
        private System.Windows.Forms.TextBox txtMemberInfo;
        private System.Windows.Forms.Label lblMemberInfo;
        private System.Windows.Forms.ComboBox cmbMember;
        private System.Windows.Forms.Label lblSelectMember;
        private System.Windows.Forms.GroupBox groupBook;
        private System.Windows.Forms.Label lblAvailability;
        private System.Windows.Forms.TextBox txtBookInfo;
        private System.Windows.Forms.Label lblBookInfo;
        private System.Windows.Forms.ComboBox cmbBook;
        private System.Windows.Forms.Label lblSelectBook;
        private System.Windows.Forms.GroupBox groupDates;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Label lblDueDate;
        private System.Windows.Forms.DateTimePicker dtpBorrowDate;
        private System.Windows.Forms.Label lblBorrowDate;
        private System.Windows.Forms.Button btnConfirmBorrow;
        private System.Windows.Forms.Panel panelReturnForm;
        private System.Windows.Forms.GroupBox groupReturnInfo;
        private System.Windows.Forms.Label lblReturnSelectMember;
        private System.Windows.Forms.ComboBox cmbReturnMember;
        private System.Windows.Forms.TextBox txtReturnBookTitle;
        private System.Windows.Forms.Label lblReturnTitle;
        private System.Windows.Forms.TextBox txtReturnBorrowDate;
        private System.Windows.Forms.Label lblReturnBorrowed;
        private System.Windows.Forms.TextBox txtReturnDueDate;
        private System.Windows.Forms.Label lblReturnDue;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label lblReturnDateLabel;
        private System.Windows.Forms.Label lblReturnStatus;
        private System.Windows.Forms.Label lblDaysInfo;
        private System.Windows.Forms.Button btnConfirmReturn;
        private System.Windows.Forms.Panel panelBorrowsList;
        private System.Windows.Forms.DataGridView dgvActiveBorrows;
        private System.Windows.Forms.Label lblActiveBorrowsHeader;
    }
}
