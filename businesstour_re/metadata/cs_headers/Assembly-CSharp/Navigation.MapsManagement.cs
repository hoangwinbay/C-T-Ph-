// Assembly: Assembly-CSharp.dll

namespace Navigation.MapsManagement
{
    // Token: 0x02000196 | TypeDefIndex: 408
    public class NavigationMapSwitcher : System.IDisposable
    {
        Type#6502 MapActivated; // 0x040005A6
        Type#55149 _mapStack; // 0x040005A7
        event Type#6501 MapActivated; // 0x1400002C
        public System.Void add_MapActivated(Type#6501 value); // 0x0600092B
        public System.Void remove_MapActivated(Type#6501 value); // 0x0600092C
        public Type#12382 TryGetCurrentActiveMap(); // 0x0600092D
        public System.Void .ctor(); // 0x0600092E
        private System.Void OnMapStack_MapActivated(Navigation.IActivatableSortingNavigation map); // 0x0600092F
        public System.Boolean TryAddActiveNavigationMap(Navigation.IActivatableSortingNavigation map); // 0x06000930
        public System.Boolean TryRemoveNavigationMap(Navigation.IActivatableSortingNavigation map); // 0x06000931
        public System.Void InsertToStack(Navigation.IActivatableSortingNavigation map); // 0x06000932
        public System.Void InactivateAllMaps(); // 0x06000933
        public System.Void ResetSavedData(Navigation.NavigationMap map); // 0x06000934
        private System.Void OnMapDestroyed(Navigation.IActivatableSortingNavigation map); // 0x06000935
        public virtual System.Void Dispose(); // 0x06000936

        // Token: 0x02000197 | TypeDefIndex: 406
        private class NavigationMapStack : System.IDisposable
        {
            Type#6502 MapActivated; // 0x040005A8
            Type#22205 _mapStack; // 0x040005A9
            Type#40737 _navigationSaver; // 0x040005AA
            event Type#6501 MapActivated; // 0x1400002D
            public System.Void add_MapActivated(Type#6501 value); // 0x06000937
            public System.Void remove_MapActivated(Type#6501 value); // 0x06000938
            public Navigation.IActivatableSortingNavigation Peek(); // 0x06000939
            public System.Void AddMap(Navigation.IActivatableSortingNavigation targetMap); // 0x0600093A
            public System.Void RemoveMap(Navigation.IActivatableSortingNavigation targetMap); // 0x0600093B
            public System.Void ResetSavedData(Navigation.NavigationMap map); // 0x0600093C
            private System.Void Add(Navigation.IActivatableSortingNavigation targetMap); // 0x0600093D
            private System.Void Remove(Navigation.IActivatableSortingNavigation targetMap); // 0x0600093E
            public System.Void InsertToStack(Navigation.IActivatableSortingNavigation navigation); // 0x0600093F
            private System.Void SetActivateMaxOrderMaps(); // 0x06000940
            private Navigation.IActivatableSortingNavigation GetTopValid(Type#22204 stack); // 0x06000941
            public System.Void SetAllMapsNotActive(); // 0x06000942
            public Type#12382 GetAllWhere(Type#10448 predicate); // 0x06000943
            private System.Void CleanMapStack(); // 0x06000944
            public virtual System.Void Dispose(); // 0x06000945
            public System.Void .ctor(); // 0x06000946

            // Token: 0x02000198 | TypeDefIndex: 405
            private sealed class <>c__DisplayClass11_0
            {
                Type#34994 navigation; // 0x040005AB
                public System.Void .ctor(); // 0x06000947
                internal System.Boolean <InsertToStack>b__0(Navigation.IActivatableSortingNavigation x); // 0x06000948
            }
        }

        // Token: 0x02000199 | TypeDefIndex: 407
        private sealed class <>c
        {
            Type#55147 <>9; // 0x040005AC
            Type#10449 <>9__5_0; // 0x040005AD
            Type#10449 <>9__11_0; // 0x040005AE
            private static System.Void .cctor(); // 0x06000949
            public System.Void .ctor(); // 0x0600094A
            internal System.Boolean <TryGetCurrentActiveMap>b__5_0(Navigation.IActivatableSortingNavigation x); // 0x0600094B
            internal System.Boolean <InactivateAllMaps>b__11_0(Navigation.IActivatableSortingNavigation x); // 0x0600094C
        }
    }

    // Token: 0x0200019A | TypeDefIndex: 409
    public class NavigationSaver
    {
        Type#8540 _savedDatas; // 0x040005AF
        public System.Boolean TryToReloadPreviousNavigationMapState(Navigation.NavigationMap map); // 0x0600094D
        private System.Boolean TryToApplySavedData(Navigation.NavigationMap map); // 0x0600094E
        public System.Void SetSavedData(Navigation.NavigationMap map); // 0x0600094F
        public System.Void ResetSavedData(Navigation.NavigationMap map); // 0x06000950
        public System.Void .ctor(); // 0x06000951
    }

    // Token: 0x0200019B | TypeDefIndex: 410
    public class NavigationMapsFinder
    {
        public Navigation.NavigationMap FindNavMapFromElementInDirection(Navigation.IActivatableNavigation from, Navigation.Direction direction, Type#8122 layers); // 0x06000952
        public System.Void .ctor(); // 0x06000953
    }

    // Token: 0x0200019C | TypeDefIndex: 413
    public class UILayersNavigationController : BusinessTour.Entity, IUILayersNavigationController
    {
        Type#18102 _navigationMaps; // 0x040005B0
        Type#13482 _layerHolder; // 0x040005B1
        Type#8123 _layers; // 0x040005B2
        Type#40726 _mapSwitcher; // 0x040005B3
        Type#40728 _mapsFinder; // 0x040005B4
        Type#37959 _inputProvider; // 0x040005B5
        Type#28949 _canBackHomeState; // 0x040005B6
        Type#6502 MapActivated; // 0x040005B7
        Type#30757 _waitForAvaliableNavigationMapsCoroutine; // 0x040005B8
        event Type#6501 MapActivated; // 0x1400002E
        public virtual System.Void add_MapActivated(Type#6501 value); // 0x06000954
        public virtual System.Void remove_MapActivated(Type#6501 value); // 0x06000955
        public System.Void .ctor(BusinessTour.IUIRoot uIRoot, BusinessTour.IContext context, Navigation.InputProvider inputProvider); // 0x06000956
        private System.Void OnMapSwitcher_MapActivated(Navigation.IActivatableSortingNavigation map); // 0x06000957
        public virtual System.Void AddMap(Navigation.NavigationMap map); // 0x06000958
        public virtual System.Void RemoveMap(Navigation.NavigationMap map); // 0x06000959
        public virtual System.Void ResetMapSavedData(Navigation.NavigationMap map); // 0x0600095A
        public virtual System.Void SetCanBackHomeState(System.Boolean state); // 0x0600095B
        private System.Void OnInputModuleStateChanged(Navigation.InputType newInput); // 0x0600095C
        private System.Boolean SetLayersHolder(BusinessTour.IUIRoot uIRoot); // 0x0600095D
        private System.Void SetLayers(); // 0x0600095E
        private System.Void OnWindowAddedToLayer(BusinessTour.GUILayer layer, UnityEngine.Transform windowTransform); // 0x0600095F
        public virtual System.Void StartToTrackAvaliableNavigationMaps(); // 0x06000960
        private System.Collections.IEnumerator WaitForAvaliableNavigationMaps(); // 0x06000961
        public virtual System.Boolean RefreshMapsSelection(); // 0x06000962
        private System.Boolean TryActivateNavigation(Navigation.IActivatableSortingNavigation navigation); // 0x06000963
        public virtual System.Boolean SwitchNavigationMap(System.String mapName, Type#24739 map); // 0x06000964
        public virtual System.Boolean SwitchNavigationMap(Navigation.IActivatableSortingNavigation map); // 0x06000965
        public virtual System.Void RemoveNavigationMap(Navigation.IActivatableSortingNavigation map); // 0x06000966
        public virtual System.Boolean MoveToOtherNavMap(Navigation.IActivatableNavigation from, Navigation.Direction direction, Type#28971 activateClosest); // 0x06000967
        public virtual System.Void NavigateHome(); // 0x06000968
        public virtual System.Void NavigatePlayerProfile(); // 0x06000969

        // Token: 0x0200019D | TypeDefIndex: 411
        private sealed class <>c__DisplayClass25_0
        {
            Type#45727 mapName; // 0x040005B9
            public System.Void .ctor(); // 0x0600096A
            internal System.Boolean <SwitchNavigationMap>b__0(Navigation.NavigationMap x); // 0x0600096B
        }

        // Token: 0x0200019E | TypeDefIndex: 412
        private sealed class <WaitForAvaliableNavigationMaps>d__22 : Type#12861, System.Collections.IEnumerator, System.IDisposable
        {
            Type#38101 <>1__state; // 0x040005BA
            Type#41085 <>2__current; // 0x040005BB
            Type#47831 <>4__this; // 0x040005BC
            System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000127
            System.Object System.Collections.IEnumerator.Current { get; } // 0x17000128
            public System.Void .ctor(System.Int32 <>1__state); // 0x0600096C
            private virtual System.Void System.IDisposable.Dispose(); // 0x0600096D
            private virtual System.Boolean MoveNext(); // 0x0600096E
            private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600096F
            private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000970
            private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000971
        }
    }

}