/*************************************************************************
 *  Copyright © 2026 Mogoson. All rights reserved.
 *------------------------------------------------------------------------
 *  File         :  InspectorButtonEditor.cs
 *  Description  :  Default.
 *------------------------------------------------------------------------
 *  Author       :  Mogoson
 *  Version      :  1.0.0
 *  Date         :  03/20/2026
 *  Description  :  Initial development version.
 *************************************************************************/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace MGS.Inspector.Editor
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    public class InspectorButtonEditor : UnityEditor.Editor
    {
        protected Dictionary<string, MethodInfo> btnMethods = new();

        protected virtual void OnEnable()
        {
            var btnAttrType = typeof(InspectorButtonAttribute);
            var methods = target.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                if (Attribute.IsDefined(method, btnAttrType))
                {
                    var btnAttr = Attribute.GetCustomAttribute(method, btnAttrType) as InspectorButtonAttribute;
                    var btnName = string.IsNullOrEmpty(btnAttr.displayName) ? method.Name : btnAttr.displayName;
                    btnMethods[btnName] = method;
                }
            }
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            OnInspectorCustomGUI();
        }

        protected virtual void OnInspectorCustomGUI()
        {
            foreach (var btnMethod in btnMethods)
            {
                if (GUILayout.Button(btnMethod.Key))
                {
                    btnMethod.Value.Invoke(target, default);
                }
            }
        }
    }
}