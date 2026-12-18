

public class Npc_Actor : C_BaseActor
{

    public bool GetHit()
    {
        if (Anim == null) return false;
        
        Anim.SetTrigger("getHit");
        return true;
    }
    
}
