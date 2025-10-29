using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_System
{
    public static class DesignModeUtil
    {
        public static bool IsDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            (Process.GetCurrentProcess().ProcessName?.Contains("devenv") ?? false);
    }
}
