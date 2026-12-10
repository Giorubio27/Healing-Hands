using HealingHands.Models;

namespace HealingHands.Services;

public class CalmingDrillService
{
    public IReadOnlyList<CalmingDrill> GetSeededDrills() =>
    [
       new()
        {
            Title = "4-7-8 Calming Breath",
            summary = "Encourages a longer exhale to help settle nervous system tension.",
            Steps =
            [
                "Inhale quietly through your nose for 4 seconds.",
                "Hold the breath gently for 7 seconds.",
                "Exhale completely through your mouth for 8 seconds.",
                "Complete up to 4 cycles without forcing the breath."
            ]
        },
        new()
        {
            Title = "5-4-3-2-1 Sensory Grounding",
            summary = "Shifts attention out of an intense urge and back into your surroundings.",
            Steps =
            [
                "Name 5 things you can see right now.",
                "Touch 4 physical textures near you (fabric, desk, wall, or floor).",
                "Listen for 3 distinct sounds in your space.",
                "Notice 2 scents and take 1 slow sip of water."
            ]
        },
        new()
        {
            Title = "Cold Water Reset",
            summary = "Uses cool temperature to interrupt a spike of restlessness or craving.",
            Steps =
            [
                "Step over to a sink or grab a cold bottle or ice cube.",
                "Splash cool water on your face or hold cold water over your wrists for 30 seconds.",
                "Unclench your jaw and drop your shoulders.",
                "Take three slow, steady breaths."
            ]
        },
        new()
        {
            Title = "10-Minute Urge Surf",
            summary = "Treats an urge like a wave that rises, peaks, and passes if you ride it out.",
            Steps =
            [
                "Set a 10-minute timer and remind yourself urges are temporary.",
                "Notice where the urge feels strongest in your body without judging it.",
                "Keep your feet planted on the floor and breathe steadily.",
                "When the timer ends, check in with how intense the urge feels now."
            ]
        },
        new()
        {
            Title = "Progressive Shoulder & Fist Release",
            summary = "Releases built-up muscle tension through deliberate tension and release.",
            Steps =
            [
                "Gently clench your fists and raise your shoulders toward your ears for 5 seconds.",
                "Let go completely and let your hands and shoulders drop for 10 seconds.",
                "Notice the contrast between tension and release.",
                "Repeat 3 times."
            ]
        },
        new()
        {
            Title = "Feet-on-Floor Anchor",
            summary = "A fast, quiet way to feel supported and present wherever you are.",
            Steps =
            [
                "Sit or stand tall with both feet flat on the ground.",
                "Press your heels lightly into the floor and feel its support.",
                "Name the day of the week and one place you are safe right now.",
                "Take two slow breaths before deciding your next step."
            ]
        },
        new()
        {
            Title = "Change-of-Room Reset",
            summary = "Breaks environmental cues tied to an urge by changing your physical space.",
            Steps =
            [
                "Stand up and walk into a different room or step outside for fresh air.",
                "Leave whatever triggered the urge behind in the previous room.",
                "Pick one simple task to do for the next 3 minutes (tidy a surface, stretch, or wash a cup).",
                "Stay in the new space until your pulse feels calmer."
            ]
        },
        new()
        {
            Title = "Color Hunt",
            summary = "Keeps your eyes and mind busy with a simple visual scan.",
            Steps =
            [
                "Pick one color you see around you right now.",
                "Find 6 objects in the room that include that color.",
                "Describe each object's shape or texture quietly to yourself.",
                "Switch to a second color if you still feel restless."
            ]
        },
        new()
        {
            Title = "Box Breathing (4-4-4-4)",
            summary = "Creates an even four-part rhythm to steady focus.",
            Steps =
            [
                "Inhale smoothly for 4 seconds.",
                "Hold gently for 4 seconds.",
                "Exhale smoothly for 4 seconds.",
                "Pause for 4 seconds before the next inhale.",
                "Repeat for 1 to 2 minutes."
            ]
        },
        new()
        {
            Title = "Drink a Full Glass of Water Mindfully",
            summary = "Adds a pause and a healthy physical routine between impulse and action.",
            Steps =
            [
                "Pour a full glass of water or grab a bottle.",
                "Notice the temperature of the glass in your hand.",
                "Take slow sips and feel the water as you swallow.",
                "Finish the glass before making any decisions."
            ]
        },
        new()
        {
            Title = "Reach-Out Check-In",
            summary = "Connects you with outside support instead of carrying the urge alone.",
            Steps =
            [
                "Pick one trusted friend, family member, mentor, or support line.",
                "Send a short message like: 'Having a tough moment—open to chatting or distracting me for 5 minutes?'",
                "Put your phone down and take two slow breaths while waiting.",
                "Do one small grounding step while you connect."
            ]
        }
    ];
}