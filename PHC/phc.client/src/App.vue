<!-- src/App.vue -->
<template>
  <div class="app-shell">
    <div class="container-fluid app-header py-2">
      <h6 class="mb-2">Smuggling Information Trace</h6>
      <ul class="nav nav-tabs align-items-center">
        <li class="nav-item" v-for="t in tabs" :key="t.id">
          <button class="nav-link d-flex align-items-center gap-2"
                  :class="{ active: t.id === activeId }"
                  @click="activeId = t.id">
            <span>{{ t.title }}</span>
            <i v-if="t.closable"
               class="bi bi-x"
               role="button"
               title="닫기"
               @click.stop="closeTab(t.id)" />
          </button>
        </li>
        <li class="nav-item ms-2">
          <button class="btn btn-sm btn-outline-primary" @click="addTab">
            <i class="bi bi-plus-lg"></i>
          </button>
        </li>
      </ul>
    </div>

    <div class="app-content">
      <div class="tab-pane-wrap">
        <component :is="currentComponent"
                   v-bind="currentProps"
                   @set-title="onSetTitle" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { computed, ref } from 'vue'
  import HelloWorld from './components/HelloWorld.vue'
  import SearchTab from './components/SearchTab.vue'

  type TabType = 'hello' | 'search'
  type Tab = { id: number; type: TabType; title: string; closable: boolean }

  const nextId = ref(2)
  const tabs = ref<Tab[]>([
    { id: 1, type: 'hello', title: 'HelloWorld', closable: false },
  ])
  const activeId = ref<number>(1)

  function addTab() {
    const id = nextId.value++
    tabs.value.push({ id, type: 'search', title: '새 검색', closable: true })
    activeId.value = id
  }

  function closeTab(id: number) {
    const idx = tabs.value.findIndex(t => t.id === id)
    if (idx === -1) return
    const closingActive = tabs.value[idx].id === activeId.value
    tabs.value.splice(idx, 1)
    if (!tabs.value.length) return
    if (closingActive) {
      const newIdx = Math.min(idx - 1, tabs.value.length - 1)
      activeId.value = tabs.value[Math.max(newIdx, 0)].id
    }
  }

  const activeTab = computed(() => tabs.value.find(t => t.id === activeId.value))

  const currentComponent = computed(() => {
    switch (activeTab.value?.type) {
      case 'hello': return HelloWorld
      case 'search': return SearchTab
      default: return HelloWorld
    }
  })

  const currentProps = computed(() => ({
    tabId: activeTab.value?.id ?? 0
  }))

  function onSetTitle(payload: { tabId: number; title: string }) {
    const t = tabs.value.find(x => x.id === payload.tabId)
    if (t) t.title = payload.title || '검색'
  }
</script>
