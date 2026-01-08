// Incremental GC Test script.
//
// This script allocates a fixed amount (kNumLinkedLists) of linked lists, to simulate 
// a managed heap of objects with references between each other (which a garbage collector
// needs to scan to find out which objects a life). Then, every frame, one of the lists
// gets replaced with a new one, allocating new memory and letting the old memory become 
// garbage, to be collected by the GC. This is to simulate a setup where there is a lot
// of memory which connections between the memory, and small (relative to the total heap) 
// amount of memory becomes garbage every frame - eventually, over the course of many
// frames, amortizing to so much garbage that a collection needs to be performed, which is
// expensive given the amount of total memory.
//
// This is a situation where incremental GC is meant to help, as it can break up the 
// collection to happen over the course of multiple frames.
// 
// The script also provides some parameters to adjust to see how these affect the results:
//
// * "VSync setting" and "Application.targetFrameRate" - as incremental GC tries to use
//   the available waiting time between frames to perform GC, this lets you try different //   timing modes to see how they affect the incremental GC.
//
// * "Sleep time per frame" also related to seeing how the GC uses available time, this 
//   setting adds a sleep every frame to artificially reduce available time.
//
// * "Size of Linked lists" - how many objects each linked list has. More objects means 
//    more work for the GC.
//
// * "GarbageCollector.incrementalTimeSliceNanoseconds" - how much time the GC should use.
//    When using vsync or Application.targetFrameRate this is not very relevant, as Unity //    will give all the available waiting time to the GC. But otherwise, 
//    incrementalTimeSliceNanoseconds controls how much time the GC will use per time
//    slice.

using UnityEngine;
using UnityEngine.Scripting;

public class IncrementalGCTestScript : MonoBehaviour
{
	int listSize = 1000;
	int newListSize;
	float sleepMs=0;
	const int kNumLinkedLists = 1000;
    string[] vsyncLabels = new[]{
    	"No VSync",
    	"Every VSync",
    	"Every other VSync"	
    };	
    ReferenceContainer[] refs = new ReferenceContainer[kNumLinkedLists];
	int frame = 0;    
    
	class ReferenceContainer
	{
		public ReferenceContainer rf;
	}
	
	ReferenceContainer MakeLinkedList()
	{
		ReferenceContainer rf = null;
		for (int i =0; i < listSize; i++)
		{
			ReferenceContainer link = new ReferenceContainer();
			link.rf = rf;
			rf = link;
		}
		return rf;
	}

    void Start()
    {
		QualitySettings.vSyncCount = 1;
		newListSize = listSize;
    }
    
    void Init()
    {
		for (int i =0; i < kNumLinkedLists; i++)
		{
			refs[i] = MakeLinkedList();
    	}
    }

    void Update()
    {
		frame++;
		refs[frame % kNumLinkedLists] = MakeLinkedList();
    	System.Threading.Thread.Sleep((int)sleepMs);
    }
    
    void OnGUI()
    {
    	GUILayout.Label("VSync setting");
    	QualitySettings.vSyncCount = GUILayout.SelectionGrid(QualitySettings.vSyncCount
    	, vsyncLabels, 1);
		
		if (QualitySettings.vSyncCount == 0)
		{
			GUILayout.Label("Application.targetFrameRate: "+Application.targetFrameRate);
			Application.targetFrameRate = (int)GUILayout.HorizontalSlider(Application.targetFrameRate, -1 , 100, GUILayout.Width(100));
		}			
		
		GUILayout.Label("Sleep time per frame: "+sleepMs+ "ms");
    	sleepMs = GUILayout.HorizontalSlider(sleepMs, 0.0f , 26.0f, GUILayout.Width(100));
    	
    	GUILayout.Label("Size of Linked lists: "+listSize);
		if (newListSize != listSize && Event.current.type == EventType.MouseUp)
		{
			listSize = newListSize;
			Init();
		}
		newListSize = (int)GUILayout.HorizontalSlider(newListSize, 1 , 5000, GUILayout.Width(100));

		
		// GUILayout.Label("GarbageCollector.incrementalTimeSliceNanoseconds: "+((double)GarbageCollector.incrementalTimeSliceNanoseconds/1000.0) + " us");
		// GarbageCollector.incrementalTimeSliceNanoseconds = (ulong)(GUILayout.HorizontalSlider((float)GarbageCollector.incrementalTimeSliceNanoseconds, 1000.0f , 10000000.0f, GUILayout.Width(100)));
    }
}