// Copyright (c) Reality Collective. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using RealityCollective.ServiceFramework.Definitions.Platforms;
using RealityCollective.ServiceFramework.Interfaces;
using RealityCollective.Utilities.Extensions;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

namespace RealityToolkit.MetaHorizon
{
    [System.Runtime.InteropServices.Guid("868c550a-28e1-494a-8dd4-2bb08e27fd9e")]
    public class MetaHorizonPlatform : BasePlatform
    {
        private bool IsXRLoaderActive => XRGeneralSettings.Instance.IsNotNull() &&
                ((XRGeneralSettings.Instance.Manager.activeLoader != null && XRGeneralSettings.Instance.Manager.activeLoader.GetType() == typeof(OpenXRLoader)) ||
                (XRGeneralSettings.Instance.Manager.activeLoaders != null && XRGeneralSettings.Instance.Manager.activeLoaders.Any(l => l.GetType() == typeof(OpenXRLoader))));

        /// <inheritdoc />
        public override bool IsAvailable => !Application.isEditor;

        /// <inheritdoc />
        public override IPlatform[] PlatformOverrides { get; } =
        {
            new AndroidPlatform(),
            new WindowsStandalonePlatform()
        };

#if UNITY_EDITOR
        /// <inheritdoc />
        public override bool IsBuildTargetAvailable =>
            base.IsBuildTargetAvailable &&
            IsXRLoaderActive;

        /// <inheritdoc />
        public override UnityEditor.BuildTarget[] ValidBuildTargets { get; } =
        {
            UnityEditor.BuildTarget.Android,
            UnityEditor.BuildTarget.StandaloneWindows64,
            UnityEditor.BuildTarget.StandaloneWindows
        };
#endif // UNITY_EDITOR
    }
}