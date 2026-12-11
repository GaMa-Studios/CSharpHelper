using System;
using Microsoft.VisualStudio.Shell;
using System.Runtime.InteropServices;
namespace CSharpHelper {
[Guid("C2B3E3E4-AB10-4C8D-9F32-7D8B9C1A0103")]
public class StudyToolWindow : ToolWindowPane {
public StudyToolWindow():base(null) { Caption="C# Developer Helper"; Content=new UI.StudyControl(); }
}
}