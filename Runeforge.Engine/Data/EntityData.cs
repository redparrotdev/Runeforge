using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Runeforge.Engine.Data;

public sealed class EntityData
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    // Transform properties
    public Vector2 Position { get; set; }
    public float Rotation { get; set; }
    public Vector2 Scale { get; set; }

    public List<ComponentData> Components { get; set; } = [];
}
