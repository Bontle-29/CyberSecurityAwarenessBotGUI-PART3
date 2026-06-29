# CyberSecurityAwarenessBotGUI-PART3
# 🔐 Cybersecurity Awareness Bot — Part 3 (POE)

**Student:** Bontle
**Student Number:** ST10454360
**Module:** PROG6221 — Programming
**Institution:** The Independent Institute of Education (IIE)
**Submission:** Part 3 / Final POE

---

## 📖 Project Overview

The Cybersecurity Awareness Bot is a Windows Forms (WinForms) GUI application
built in C# using .NET 8. It serves as a virtual cybersecurity assistant that
educates South African citizens about online safety through interactive
conversation, quizzes, task management, and activity tracking.

This project was built across three parts:

- **Part 1** — Command-line chatbot with basic cybersecurity awareness responses
- **Part 2** — GUI upgrade using Windows Forms with keyword detection and
  sentiment analysis
- **Part 3 (POE)** — Extended GUI with task assistant, quiz game, NLP
  simulation, and activity log

---

## 🖥️ Features

### 💬 Chat (Parts 1 & 2 — Preserved)
- Greets the user and asks for their name
- Remembers the user's name and favourite cybersecurity topic
- Detects sentiment (worried, confused, curious, frustrated, positive)
- Responds to cybersecurity topics: passwords, phishing, scams,
  privacy, safe browsing, Wi-Fi security
- Follow-up tip system ("tell me more", "give me another tip")
- Plays a greeting WAV audio file on startup

### 📋 Task Assistant (Part 3 — Task 1)
- Add cybersecurity tasks with a title and optional reminder
- Tasks are stored in a MySQL database (CyberBotDB)
- View all tasks in a list with status, reminder, and date added
- Mark tasks as completed or delete them
- Changes reflect immediately in the database

### 🧠 Cybersecurity Quiz (Part 3 — Task 2)
- 12 questions covering phishing, passwords, safe browsing,
  2FA, social engineering, and more
- Mix of multiple-choice and true/false question formats
- One question displayed at a time
- Immediate feedback after each answer with an explanation
- Final score with personalised feedback message

🤖 NLP Simulation (Part 3 — Task 3)
- Keyword detection using string manipulation
- Recognises varied phrasings of user commands, for example:
  - "Remind me to enable 2FA" → adds a task
  - "Show my tasks" → displays task list
  - "Quiz me" → starts the quiz
  - "What have you done for me?" → shows activity log
- Reduces "I didn't understand that" responses


📜 Activity Log (Part 3 — Task 4)
- Records all significant chatbot actions with timestamps
- Logs: tasks added, reminders set, quiz started/completed,
  user identification, topic interest
- View last 10 actions or full log history
- Accessible via the Activity Log tab or chat commands

