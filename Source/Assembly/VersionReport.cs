/*
 * VersionReport.cs
 *
 * Print the assembly title and version to the KSP logs
 *
 * Copyright (C) 2014 Bill Currie <bill@taniwha.org>
 *
 * Author: Bill Currie <bill@taniwha.org>
 * Date: 2014/9/30
 *
 * This program is free software; you can redistribute it and/or
 * modify it under the terms of the GNU General Public License
 * as published by the Free Software Foundation; either version 2
 * of the License, or (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
 *
 * See the GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program; if not, write to:
 *
 *     Free Software Foundation, Inc.
 *     59 Temple Place - Suite 330
 *     Boston, MA  02111-1307, USA
 *
 */

using System.Reflection;
using UnityEngine;

namespace TalisarFilter
{
    [KSPAddon(KSPAddon.Startup.Instantly, true)]
    public class TalisarFilterVersionReport : MonoBehaviour
    {
        private static string _version;

        private void Start()
        {
            Debug.Log(GetVersion());
            Destroy(this);
        }

        private static string GetVersion()
        {
            if (_version != null)
                return _version;

            Assembly asm = Assembly.GetCallingAssembly();
            string title = GetAssemblyTitle(asm);
            _version = title + " " + GetAssemblyVersionString(asm);
            return _version;
        }

        private static string GetAssemblyTitle(Assembly assembly)
        {
            string title = assembly.GetName().Name;

            object[] cattrs = assembly.GetCustomAttributes(true);
            foreach (object attr in cattrs)
            {
                if (attr is AssemblyTitleAttribute tattr)
                {
                    title = tattr.Title;
                    break;
                }
            }

            return title;
        }

        private static string GetAssemblyVersionString(Assembly assembly)
        {
            string version = assembly.GetName().Version.ToString();

            object[] cattrs = assembly.GetCustomAttributes(true);
            foreach (object attr in cattrs)
            {
                if (attr is AssemblyInformationalVersionAttribute vattr)
                {
                    version = vattr.InformationalVersion;
                    break;
                }
            }

            return version;
        }
    }
}