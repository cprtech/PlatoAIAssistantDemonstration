# Plato AI Assistant for Windows Forms and ASPNet Core

![.NET 10](https://img.shields.io/badge/.NET-10-blue)
![Windows](https://img.shields.io/badge/Windows-WinForms-blue)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4)
![OpenAI](https://img.shields.io/badge/OpenAI-GPT--5-green)
![Azure OpenAI](https://img.shields.io/badge/Azure-OpenAI-blue)
![Grok](https://img.shields.io/badge/AI-Grok-black)
![Commercial Use](https://img.shields.io/badge/Commercial%20Use-Permitted-brightgreen)
![Royalty Free](https://img.shields.io/badge/Royalty-Free-brightgreen)
![Runtime Fees](https://img.shields.io/badge/Runtime%20Fees-None-brightgreen)
![Source Code](https://img.shields.io/badge/Source%20Code-Proprietary-blue)
![Redistribution](https://img.shields.io/badge/Redistribution-Restricted-orange)

**Plato AI Assistant** is a .NET 10 component that allows developers to embed a modern AI assistant into WinForms applications and AspNet core applications with only a few lines of code.

The component provides a ChatGPT-style user experience with streaming responses, multiple conversation tabs, file attachments, vector datasets, artifacts, web search, and extensive customization.

It is compatible with OpenAI and Microsoft Azure OpenAI GPT-5.X LLMs. More LLMs will be supported directly. Grok is experimental but lsrgely supported. 

Models Compatibility: GPT5.X, Experimental Grok

![Plato AI Assistant Main Window](https://i.imgur.com/SF0JTUc.png)

---

# Features

- Renders streaming Html responses with appealing fonts, glyphs and graphics
- Persists conversations and generated file attachments indefinitely until user removes or prunes conversations
- Collapsible prompt history command bar
- Collapsible conversation command bar
- Search across conversations for search terms, loading if necessary the conversations containing them 
- Search bars for prompt history and conversations
- Create and manage Vector Stores, along with adding files to a Vector Store
- Submit prompts referencing a Vector Store for file analysis
- Upload files (ephemerally) for analysis
- Use the remote prompt api for sending prompts to the control and receiving answers on a handler.
- User defined pruning of conversation turns
- Choose from 3 themes, Dark, Light and Color
- Adjust font sizes within conversation windows
- Include on demand File and Web OpenAI tools for real time web searching and Vector Store file processing respectively
- Set Reasoning level, Low, Medium, and High
- Choose from a list of user defined models, e.g. gpt-5.2, … , gpt5.6
- Print whole Conversations WYSIWYG
- Stop the assistant from answering ahead of time
- File Manager for managing uploaded files via the attachments or vector store APIs
- Conversation generated files manager for retrieving files associated with a conversation
- All backend functions available when used as headless
- and more...



---

# Supported Platforms

- .NET 10
- WinForms
- Aspnet Core
- Any .NET application capable of hosting the component

---

# Installation

Install from NuGet

```powershell
Install-Package Plato.AI.Assistant
```

or

```bash
dotnet add package Plato.AI.Assistant
```

---

# Quick Start

See Installation and Quick Start from Plato.AI.Assistant help site at https://www.cpr-tech.com/Help/PlatoAIAssistant. 

---


---

# Required Runtime Dependencies

The following runtime components are required.

Plato.QueryEngine

Plato.AIAssistant.Core

Plato.AI.Assistant (for Winforms)

Microsoft.Web.WebView2

Microsoft.Data.SqlClient

Newtonsoft.Json

For document export functionality:

- DevExpress.Data
- DevExpress.Drawing
- DevExpress.Office.Core
- DevExpress.Pdf.Core
- DevExpress.RichEdit.Core

> **Note**
>
> Plato AI Assistant uses DevExpress runtime libraries internally for document export. The public API does **not** expose DevExpress types. Application developers interact only with the Plato AI Assistant API.

---

# Documentation

Complete documentation is available at

https://www.cpr-tech.com/Help/PlatoAIAssistant/

---


# Support

Documentation

https://www.cpr-tech.com/Help/PlatoAIAssistant/

---
