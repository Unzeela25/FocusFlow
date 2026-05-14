using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FocusFlow
{
    public abstract class State_Pattern
    { 
        public abstract string GetCssClass();
    }
    public class LightTheme : State_Pattern
    {
        public override string GetCssClass() => "light-theme";
    }

    public class DarkTheme : State_Pattern 
    {
        public override string GetCssClass() => "dark-theme";
    }
    public class ThemeContext
    {
        private State_Pattern _currentTheme;

        public ThemeContext()
        {
            _currentTheme = new LightTheme(); // default
        }

        public void Toggle()
        {
            if (_currentTheme is LightTheme)
                _currentTheme = new DarkTheme();
            else
                _currentTheme = new LightTheme();
        }

        public string GetCssClass() => _currentTheme.GetCssClass();
    }

}