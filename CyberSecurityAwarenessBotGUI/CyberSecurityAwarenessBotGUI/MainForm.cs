using CyberSecurityAwarenessBot.Services;

namespace CyberSecurityAwarenessBot
{
    /// <summary>
    /// Part 3 MainForm: Extended GUI with tabs for Chat, Tasks, Quiz, and Activity Log.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly ChatbotService _chatbotService;
        private readonly DatabaseService _dbService;
        private readonly AudioPlayer _audioPlayer;

        // ── Tab Control ──
        private TabControl tabControl = null!;
        private TabPage tabChat = null!;
        private TabPage tabTasks = null!;
        private TabPage tabQuiz = null!;
        private TabPage tabLog = null!;

        // ── Chat Tab Controls ──
        private RichTextBox rtbChat = null!;
        private TextBox txtInput = null!;
        private Button btnSend = null!;
        private Button btnClear = null!;

        // ── Tasks Tab Controls ──
        private ListView lvTasks = null!;
        private TextBox txtTaskTitle = null!;
        private TextBox txtTaskReminder = null!;
        private Button btnAddTask = null!;
        private Button btnCompleteTask = null!;
        private Button btnDeleteTask = null!;
        private Button btnRefreshTasks = null!;

        // ── Quiz Tab Controls ──
        private RichTextBox rtbQuiz = null!;
        private Button btnA = null!;
        private Button btnB = null!;
        private Button btnC = null!;
        private Button btnD = null!;
        private Button btnStartQuiz = null!;
        private Label lblQuizStatus = null!;

        // ── Log Tab Controls ──
        private RichTextBox rtbLog = null!;
        private Button btnRefreshLog = null!;
        private Button btnFullLog = null!;

        public MainForm()
        {
            // Remove or comment out the following line:
            // InitializeComponent();
            _chatbotService = new ChatbotService();
            _dbService = new DatabaseService();
            _audioPlayer = new AudioPlayer();
            BuildGui();
            StartApplication();
        }

        private void BuildGui()
        {
            this.Text = "Cybersecurity Awareness Bot — Part 3";
            this.Width = 950;
            this.Height = 700;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(20, 30, 48);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ── Header Label ──
            var lblHeader = new Label
            {
                Text = "🔐 Cybersecurity Awareness Bot",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Cyan,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            lblHeader.SetBounds(0, 8, 940, 40);

            // ── Tab Control ──
            tabControl = new TabControl
            {
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            tabControl.SetBounds(10, 55, 920, 590);

            tabChat = new TabPage("💬 Chat");
            tabTasks = new TabPage("📋 Tasks");
            tabQuiz = new TabPage("🧠 Quiz");
            tabLog = new TabPage("📜 Activity Log");

            tabControl.TabPages.Add(tabChat);
            tabControl.TabPages.Add(tabTasks);
            tabControl.TabPages.Add(tabQuiz);
            tabControl.TabPages.Add(tabLog);

            BuildChatTab();
            BuildTasksTab();
            BuildQuizTab();
            BuildLogTab();

            this.Controls.Add(lblHeader);
            this.Controls.Add(tabControl);
        }

        // ─────────────────────────────────────────────
        // CHAT TAB
        // ─────────────────────────────────────────────
        private void BuildChatTab()
        {
            tabChat.BackColor = Color.FromArgb(30, 42, 60);

            rtbChat = new RichTextBox
            {
                ReadOnly = true,
                BackColor = Color.FromArgb(15, 20, 35),
                ForeColor = Color.LightCyan,
                Font = new Font("Segoe UI", 10),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BorderStyle = BorderStyle.None
            };
            rtbChat.SetBounds(10, 10, 890, 460);

            txtInput = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(40, 55, 75),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtInput.SetBounds(10, 480, 690, 35);
            txtInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { SendChatMessage(); e.SuppressKeyPress = true; } };

            btnSend = new Button
            {
                Text = "Send",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Cyan,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnSend.SetBounds(710, 480, 90, 35);
            btnSend.Click += (s, e) => SendChatMessage();

            btnClear = new Button
            {
                Text = "Clear",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClear.SetBounds(810, 480, 90, 35);
            btnClear.Click += (s, e) => { rtbChat.Clear(); AppendBot("Chat cleared."); };

            tabChat.Controls.AddRange(new Control[] { rtbChat, txtInput, btnSend, btnClear });
        }

        // ─────────────────────────────────────────────
        // TASKS TAB
        // ─────────────────────────────────────────────
        private void BuildTasksTab()
        {
            tabTasks.BackColor = Color.FromArgb(30, 42, 60);

            var lblTitle = new Label { Text = "📋 Cybersecurity Task Assistant", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.Cyan, AutoSize = true };
            lblTitle.SetBounds(10, 8, 400, 30);

            var lblTaskTitle = new Label { Text = "Task Title:", ForeColor = Color.White, Font = new Font("Segoe UI", 10), AutoSize = true };
            lblTaskTitle.SetBounds(10, 50, 100, 25);

            txtTaskTitle = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(40, 55, 75),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtTaskTitle.SetBounds(120, 48, 500, 28);

            var lblReminder = new Label { Text = "Reminder:", ForeColor = Color.White, Font = new Font("Segoe UI", 10), AutoSize = true };
            lblReminder.SetBounds(10, 85, 100, 25);

            txtTaskReminder = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(40, 55, 75),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "e.g. 3 days or 2025-12-01 (optional)"
            };
            txtTaskReminder.SetBounds(120, 83, 300, 28);

            btnAddTask = new Button
            {
                Text = "➕ Add Task",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.MediumSeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddTask.SetBounds(120, 120, 130, 35);
            btnAddTask.Click += BtnAddTask_Click;

            btnCompleteTask = new Button
            {
                Text = "✅ Mark Done",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCompleteTask.SetBounds(265, 120, 130, 35);
            btnCompleteTask.Click += BtnCompleteTask_Click;

            btnDeleteTask = new Button
            {
                Text = "🗑️ Delete",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDeleteTask.SetBounds(410, 120, 120, 35);
            btnDeleteTask.Click += BtnDeleteTask_Click;

            btnRefreshTasks = new Button
            {
                Text = "🔄 Refresh",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.DarkOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefreshTasks.SetBounds(545, 120, 110, 35);
            btnRefreshTasks.Click += (s, e) => RefreshTaskList();

            lvTasks = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = Color.FromArgb(15, 20, 35),
                ForeColor = Color.LightCyan,
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.None
            };
            lvTasks.Columns.Add("ID", 40);
            lvTasks.Columns.Add("Status", 70);
            lvTasks.Columns.Add("Title", 250);
            lvTasks.Columns.Add("Reminder", 150);
            lvTasks.Columns.Add("Added", 140);
            lvTasks.SetBounds(10, 170, 900, 350);

            tabTasks.Controls.AddRange(new Control[] {
                lblTitle, lblTaskTitle, txtTaskTitle,
                lblReminder, txtTaskReminder,
                btnAddTask, btnCompleteTask, btnDeleteTask, btnRefreshTasks,
                lvTasks
            });

            RefreshTaskList();
        }

        private void BtnAddTask_Click(object? sender, EventArgs e)
        {
            string title = txtTaskTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a task title.", "Missing Title", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reminder = txtTaskReminder.Text.Trim();
            string response = _chatbotService.ProcessInput($"Add task {title}" + (string.IsNullOrWhiteSpace(reminder) ? "" : $" remind me in {reminder}"));
            // Handle the reminder confirmation step via chat
            if (!string.IsNullOrWhiteSpace(reminder))
                _chatbotService.ProcessInput(reminder);
            else
                _chatbotService.ProcessInput("no");

            MessageBox.Show($"Task '{title}' has been saved!", "Task Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtTaskTitle.Clear();
            txtTaskReminder.Clear();
            RefreshTaskList();
        }

        private void BtnCompleteTask_Click(object? sender, EventArgs e)
        {
            if (lvTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a task to mark as complete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = int.Parse(lvTasks.SelectedItems[0].Text);
            _dbService.MarkTaskCompleted(id);
            _chatbotService.ProcessInput($"complete task {id}");
            RefreshTaskList();
        }

        private void BtnDeleteTask_Click(object? sender, EventArgs e)
        {
            if (lvTasks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a task to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = int.Parse(lvTasks.SelectedItems[0].Text);
            var confirm = MessageBox.Show($"Delete task ID {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _dbService.DeleteTask(id);
                _chatbotService.ProcessInput($"delete task {id}");
                RefreshTaskList();
            }
        }

        private void RefreshTaskList()
        {
            lvTasks.Items.Clear();
            var tasks = _dbService.GetAllTasks();
            foreach (var t in tasks)
            {
                var item = new ListViewItem(t.Id.ToString());
                item.SubItems.Add(t.IsCompleted ? "✅ Done" : "⏳ Pending");
                item.SubItems.Add(t.Title);
                item.SubItems.Add(string.IsNullOrWhiteSpace(t.ReminderDate) ? "—" : t.ReminderDate);
                item.SubItems.Add(t.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
                if (t.IsCompleted) item.ForeColor = Color.Gray;
                lvTasks.Items.Add(item);
            }
        }

        // ─────────────────────────────────────────────
        // QUIZ TAB
        // ─────────────────────────────────────────────
        private void BuildQuizTab()
        {
            tabQuiz.BackColor = Color.FromArgb(30, 42, 60);

            var lblTitle = new Label { Text = "🧠 Cybersecurity Quiz", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.Cyan, AutoSize = true };
            lblTitle.SetBounds(10, 8, 400, 30);

            rtbQuiz = new RichTextBox
            {
                ReadOnly = true,
                BackColor = Color.FromArgb(15, 20, 35),
                ForeColor = Color.LightCyan,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            rtbQuiz.SetBounds(10, 45, 900, 340);
            rtbQuiz.Text = "Click 'Start Quiz' to begin the cybersecurity knowledge quiz!\nYou will answer 12 questions covering phishing, passwords, safe browsing, and more.";

            lblQuizStatus = new Label
            {
                Text = "Quiz not started",
                ForeColor = Color.Yellow,
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                AutoSize = true
            };
            lblQuizStatus.SetBounds(10, 393, 400, 25);

            btnStartQuiz = new Button
            {
                Text = "▶ Start Quiz",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.DarkCyan,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnStartQuiz.SetBounds(10, 420, 150, 40);
            btnStartQuiz.Click += (s, e) => SendQuizMessage("start quiz");

            btnA = CreateAnswerButton("A", 10, 470, () => SendQuizMessage("a"));
            btnB = CreateAnswerButton("B", 180, 470, () => SendQuizMessage("b"));
            btnC = CreateAnswerButton("C", 350, 470, () => SendQuizMessage("c"));
            btnD = CreateAnswerButton("D", 520, 470, () => SendQuizMessage("d"));

            SetAnswerButtonsEnabled(false);

            tabQuiz.Controls.AddRange(new Control[] {
                lblTitle, rtbQuiz, lblQuizStatus,
                btnStartQuiz, btnA, btnB, btnC, btnD
            });
        }

        private Button CreateAnswerButton(string label, int x, int y, Action onClick)
        {
            var btn = new Button
            {
                Text = $"Answer {label}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 80, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.SetBounds(x, y, 150, 40);
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void SendQuizMessage(string answer)
        {
            string response = _chatbotService.ProcessInput(answer);
            rtbQuiz.Text = response;

            bool quizRunning = _chatbotService.ProcessInput("dummy_check_state") != response
                               && response.Contains("Question");
            // Simpler: enable answer buttons when quiz is active (response has "Question")
            bool hasQuestion = response.Contains("Question") || response.Contains("Type your answer");
            SetAnswerButtonsEnabled(hasQuestion);
            lblQuizStatus.Text = hasQuestion ? "Quiz in progress — select your answer below" : "Quiz ended";
        }

        private void SetAnswerButtonsEnabled(bool enabled)
        {
            btnA.Enabled = enabled;
            btnB.Enabled = enabled;
            btnC.Enabled = enabled;
            btnD.Enabled = enabled;
        }

        // ─────────────────────────────────────────────
        // ACTIVITY LOG TAB
        // ─────────────────────────────────────────────
        private void BuildLogTab()
        {
            tabLog.BackColor = Color.FromArgb(30, 42, 60);

            var lblTitle = new Label { Text = "📜 Activity Log", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.Cyan, AutoSize = true };
            lblTitle.SetBounds(10, 8, 400, 30);

            rtbLog = new RichTextBox
            {
                ReadOnly = true,
                BackColor = Color.FromArgb(15, 20, 35),
                ForeColor = Color.LightGreen,
                Font = new Font("Consolas", 10),
                BorderStyle = BorderStyle.None,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            rtbLog.SetBounds(10, 45, 900, 460);
            rtbLog.Text = "Activity log will appear here. Click 'Refresh Log' to see recent actions.";

            btnRefreshLog = new Button
            {
                Text = "🔄 Recent Log (Last 10)",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefreshLog.SetBounds(10, 515, 200, 35);
            btnRefreshLog.Click += (s, e) => { rtbLog.Text = _chatbotService.ProcessInput("show activity log"); };

            btnFullLog = new Button
            {
                Text = "📋 Full Log",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.DarkSlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnFullLog.SetBounds(225, 515, 160, 35);
            btnFullLog.Click += (s, e) => { rtbLog.Text = _chatbotService.ProcessInput("show full log"); };

            tabLog.Controls.AddRange(new Control[] { lblTitle, rtbLog, btnRefreshLog, btnFullLog });
        }

        // ─────────────────────────────────────────────
        // SHARED CHAT HELPERS
        // ─────────────────────────────────────────────
        private void StartApplication()
        {
            _audioPlayer.PlayGreeting();
            string welcome = _chatbotService.StartBot();
            AppendBot(welcome);
        }

        private void SendChatMessage()
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;
            AppendUser(input);
            string response = _chatbotService.ProcessInput(input);
            AppendBot(response);
            txtInput.Clear();
            txtInput.Focus();
        }

        private void AppendUser(string message)
        {
            rtbChat.SelectionColor = Color.Yellow;
            rtbChat.AppendText($"You: {message}\n");
        }

        private void AppendBot(string message)
        {
            rtbChat.SelectionColor = Color.Cyan;
            rtbChat.AppendText($"Bot: {message}\n\n");
            rtbChat.ScrollToCaret();
        }
    }
}