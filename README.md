# CyberGuard ChatBot - Part 2

## Project Overview
CyberGuard is a C# Windows Forms application built to teach users about cybersecurity basics. This project fulfills Part 2 of the course requirements, transitioning the chatbot into a graphical user interface (GUI) with state management, sentiment analysis, and event-driven architecture.

## Features
* **GUI Interface:** Interactive Windows Forms implementation.
* **Memory & State:** Remembers the user's name and previous conversation topics using a `User` class.
* **Sentiment Awareness:** Detects emotional keywords (like "worried") to provide empathetic, relevant responses.
* **Randomized Knowledge Base:** Uses dynamic `List<string>` structures to ensure varied responses.
* **Decoupled Design:** Implements `Delegates` to bridge the logic between the Bot Engine and the UI.
* **Audio Integration:** Features voice synthesis and custom sound triggers.

## Prerequisites
* Visual Studio 2022 or higher.
* .NET Framework (compatible with your project version).

## How to Run
1. Clone this repository or download the ZIP folder.
2. Open the `CyberGaurdChatBot.sln` file in Visual Studio.
3. Ensure the `Resources` folder is present in your root directory with the required audio files (`greeting.wav`).
4. Build the solution (Build > Rebuild Solution).
5. Run the application (F5).

## Architecture
The project utilizes an Event-Driven Architecture. The `BotEngine` functions as the controller, while `Form1` handles user inputs via events. The use of `Delegates` ensures that the logic is independent of the display method.



## License
This project was developed for academic purposes as part of the CyberGuard development module.