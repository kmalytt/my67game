using UnityEngine;

public class ToolHit:MonoBehaviour
{
    // Інструмент, потрібний для удару (None — будь-що)
    public virtual ToolType RequiredTool => ToolType.None;

    public virtual void Hit()
    {

    }
}
