using System.Collections.Generic;

namespace AutomatonEditor;

public static class AutomatonRegistry
{
    public static Dictionary<State, StateVisuals> StateMap = new();
    public static Dictionary<Transition, TransitionVisuals> TransitionMap = new();

    public static StateVisuals GetVisuals(State state)
    {
        if (state == null)
        {
            return new StateVisuals();
        }

        if (!StateMap.TryGetValue(state, out var v))
        {
            v = new StateVisuals();
            StateMap[state] = v;
        }

        return v;
    }

    public static TransitionVisuals GetVisuals(Transition t)
    {
        if (t == null)
        {
            return new TransitionVisuals(new Transition());
        }

        if (!TransitionMap.TryGetValue(t, out var v))
        {
            v = new TransitionVisuals(t);
            TransitionMap[t] = v;
        }

        return v;
    }

    public static void Remove(State state)
    {
        if (state != null)
        {
            StateMap.Remove(state);
        }
    }

    public static void Remove(Transition t)
    {
        if (t != null)
        {
            TransitionMap.Remove(t);
        }
    }
}
