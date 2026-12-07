using Barotrauma;
using Barotrauma.Plugins;
using IronPython;
using IronPython.Hosting;
using Microsoft.Scripting.Hosting;

namespace Barotrauma.Py;

public partial class Plugin
{
    public partial void InitProjectSpecific()
    {

        ScriptEngine Engine = Python.CreateEngine();

        Engine.Execute("print('hello!')");

    }
}