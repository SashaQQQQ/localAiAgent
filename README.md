# localAiAgent

To use this program user needs to install Ollama. Using Ollama we need to download two local AI model: qwen3.8:27b, qwen2.5:7b. 
Quick tutorial: 
1. Open cmd.
2. Write ollama pull qwen3.8:27b - that will start the download of stronger model
3. Write ollama pull qwen2.5:7b - that will start the download of faster model

When models are installed open deploy the repo.
Repo represents the agent which is design to check x509 certificates and if needed, send the notification about upcoming expiry date (however to send the notification network connection is required).
Just follow the instructions provided by the agent.

Also program leaves the loggs of each session in a core folder.
