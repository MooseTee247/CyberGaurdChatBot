Cyber Guard Awareness Chatbot
Project Overview
The Cyber Guard Awareness Chatbot is a GUI-based desktop application developed for the Cybersecurity Awareness POE. It serves as an interactive educational tool designed to help users manage their cybersecurity tasks, test their knowledge through a mini-game, and learn about online security practices through a simulated Natural Language Processing (NLP) interface.

Features
Task Assistant: A database-driven task manager to help users organize cybersecurity actions (e.g., enabling 2FA).

Cybersecurity Quiz: An interactive mini-game that tests users on topics like phishing, password strength, and ransomware.

NLP Simulation: A responsive chatbot engine that recognizes keywords and maintains conversational state.

Activity Logging: A built-in logger that records user actions and bot interactions to an ActivityLog.txt file for transparency.

Database Persistence: Uses SQLite to ensure tasks are saved across sessions.

Technical Stack
Language: C#

Framework: Windows Forms (WinForms)

Database: SQLite

Voice: System.Speech.Synthesis for text-to-speech feedback.

How to Run
Ensure you have Visual Studio installed with the ".NET desktop development" workload.

Clone this repository to your local machine.

Open the .sln file in Visual Studio.

Open the NuGet Package Manager and ensure System.Data.SQLite is installed.

Build the solution (Build > Rebuild Solution).

Press Start to launch the application.

Project Structure
DatabaseHelper.cs: Manages SQLite connection and table initialization.

TaskManager.cs: Logic for adding, viewing, completing, and deleting cybersecurity tasks.

QuizManager.cs: Handles quiz questions, scoring, and answer validation.

ChatBotEngine.cs: Processes user inputs and manages the chatbot's state.

ActivityLogger.cs: Handles file-based logging of user activity.

Form1.cs: The graphical user interface (GUI) logic.Cybersecurity Awareness

Task: Part 3 POE