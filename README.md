# 📦 Lost & Found System – File Processing Project (C# WinForms)

This is a desktop application designed to manage Lost and Found items inside the campus.  
The system allows adding, viewing, searching, and deleting items, with all data stored in **JSON files** instead of using a traditional database.

This project was developed as part of the **File Processing course** at **El-Shorouk Academy**.

---

## 👥 Team Members
- **Khaled Aidia**
- **Mazen Ahmed**
- **Mohamed Sayed**
- **Mostafa Mohamed**
- **Hassan Atef**
  
---

## 🚀 Project Features
- Add Lost or Found items with auto-generated unique IDs  
- View all items in a clean DataGridView  
- Search items by name (supports partial search)  
- Delete items by ID  
- Double-click items to load them back into the form for editing  
- All data stored in:
  - `Lost_items.json`
  - `Found_items.json`
- Uses **File Processing** with `Newtonsoft.Json` for serialization/deserialization

---

## 🛠️ Technologies Used
- **C# Windows Forms**
- **JSON File Storage**
- **Newtonsoft.Json**
- **File Processing Concepts**
- .NET Framework

---

## 📁 Project Structure
- MainForm.cs → Main dashboard with statistics (Total Lost / Total Found)
- LostForm.cs → Manage lost items (Add, View, Search, Delete)
- FoundForm.cs → Manage found items (Add, View, Search, Delete)
- Item.cs → Data model for items
- Lost_items.json → File storing lost items
- Found_items.json → File storing found items

---

## ▶️ How to Run the Project
1. Clone or download the repository  
2. Open the `.sln` file using **Visual Studio**  
3. Restore NuGet packages if needed  
4. Run the project (F5)

---

## 💡 Future Improvements
- Improve ID generation (switch from random to formatted padded IDs)
- Add SQLite or SQL Server database instead of JSON storage
- Add login system for admins
- Add export to PDF/Excel
- Add better validation for input fields

---

## 📬 Contact
- For any inquiries or improvements, feel free to contact 
- https://www.linkedin.com/in/khaled-aidia-155074324/

---

# 🎉 Special Notes
This project was created with the goal of applying **File Processing concepts** practically in a real-life scenario (Campus Lost & Found).  
It demonstrates how to:
- Store objects as JSON  
- Load data from files  
- Process lists in memory  
- Update UI dynamically  

---

## 📸 Screenshots
- Main Form
<img width="1296" height="648" alt="image" src="https://github.com/user-attachments/assets/1330c9a4-cee2-4f1f-bb76-1e983b730a85" />

- Lost Form
<img width="1292" height="643" alt="image" src="https://github.com/user-attachments/assets/cc16ee73-c521-4f8d-a589-c15b3c01dadc" />

- Found Form
<img width="1292" height="646" alt="image" src="https://github.com/user-attachments/assets/ae0f5b5e-b962-4bad-9751-8947b47704ba" />

