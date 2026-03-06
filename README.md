# IPC Communication Demo using .NET (WPF + MVVM)

## Overview

This project demonstrates **Inter-Process Communication (IPC)** in **.NET** using **Named Pipes** between two independent applications.

The demo includes a **WPF UI implementation following the MVVM design pattern** where one application sends a message and another application receives it.

This project helps understand how applications communicate while running in separate memory spaces.

---

## Applications

The solution contains **two WPF applications**:

### 1. SenderApp.UI

* Provides a UI to send messages
* Uses **NamedPipeClientStream**
* Sends messages to the receiver process

### 2. ReceiverApp.UI

* Waits for incoming messages
* Uses **NamedPipeServerStream**
* Displays received messages in the UI

---

## Architecture

Sender and Receiver communicate using **Named Pipes**.

```
SenderApp.UI
      │
      │ NamedPipeClient
      ▼
Named Pipe Communication
      ▲
      │ NamedPipeServer
ReceiverApp.UI
```

---

## Project Structure

```
IPC-Demo-UI
│
├── SenderApp.UI
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
│
├── ReceiverApp.UI
│   ├── Models
│   ├── Services
│   │   └── PipeService.cs
│   ├── ViewModels
│   │   └── MainViewModel.cs
│   └── MainWindow.xaml
```

---

## Technologies Used

* C#
* .NET 8
* WPF (Windows Presentation Foundation)
* MVVM Design Pattern
* Named Pipes (IPC)

---

## How IPC Works in this Project

1. Receiver application starts first and creates a **Named Pipe Server**.
2. Receiver waits for incoming connections.
3. Sender application connects using **Named Pipe Client**.
4. Sender sends a message.
5. Receiver reads and displays the message in the UI.

---

## Running the Project

### Step 1

Open the solution in **Visual Studio**

### Step 2

Set **Multiple Startup Projects**

```
ReceiverApp.UI → Start
SenderApp.UI → Start
```

### Step 3

Run the project

### Step 4

Type a message in **SenderApp.UI** and click **Send Message**

### Step 5

The message will appear in **ReceiverApp.UI**

---

## Example Output

Sender UI

```
IPC Sender
[ Hello from Sender ]
[ Send Message ]
```

Receiver UI

```
IPC Receiver
Waiting for incoming messages...

Hello from Sender
```

---

## Learning Outcomes

This project demonstrates:

* Inter-Process Communication (IPC)
* Named Pipe communication in .NET
* Client-Server architecture
* MVVM design pattern in WPF
* Communication between two independent applications

---

## Author

**Gyandutt Mishra**

GitHub
https://github.com/Gyan-Mishra-dev



<img width="1902" height="1017" alt="image" src="https://github.com/user-attachments/assets/7afd92d8-f19b-41b6-94b5-0e05b7ba5d80" />
