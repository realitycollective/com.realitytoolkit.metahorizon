// Copyright (c) Reality Collective. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using RealityCollective.ServiceFramework.Attributes;
using RealityToolkit.Player;
using RealityToolkit.Player.Rigs;

namespace RealityToolkit.MetaHorizon.Player.Rigs
{
    [RuntimePlatform(typeof(MetaHorizonPlatform))]
    [System.Runtime.InteropServices.Guid("5caa2fb0-f351-46c1-9d09-df1397e35526")]
    public class MetaHorizonPlayerRigServiceModule : BasePlayerRigServiceModule, IMetaHorizonPlayerRigServiceModule
    {
        /// <inheritdoc />
        public MetaHorizonPlayerRigServiceModule(string name, uint priority, BasePlayerRigServiceModuleProfile profile, IPlayerService parentService)
            : base(name, priority, profile, parentService)
        {
        }
    }
}
