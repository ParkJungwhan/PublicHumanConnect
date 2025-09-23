<script setup lang="ts">
  import { ref } from 'vue'
  import MindMapView from './MindMapView.vue'

  const props = defineProps<{ tabId: number }>()
  const emit = defineEmits<{
    (e: 'set-title', payload: { tabId: number; title: string }): void
  }>()

  const name = ref('')
  const root = ref<any>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function submit() {
    emit('set-title', { tabId: props.tabId, title: name.value })

    loading.value = true
    error.value = null
    try {
      // API 호출 (.NET Controller)
      console.log("input :", name.value)
      const res = await fetch('/api/graph/person/${encodeURIComponent(name.value)}?limit=50')
      console.log(res)
      console.log("sss")
      if (!res.ok) throw new Error(await res.text())
      console.log("json start")
      const data = await res.json()
      console.log(data)
      // simple-mind-map에 맞는 전체 데이터 그대로 root에
      root.value = data
      console.log("person complete")
    } catch (e: any) {
      error.value = e.message
    } finally {
      loading.value = false
    }
  }
</script>

<template>
  <div class="h-100 d-flex flex-column">
    <!-- 검색 폼 -->
    <div class="p-3 border-bottom">
      <form class="row gy-2 gx-2 align-items-center" @submit.prevent="submit">
        <div class="col-auto">
          <input v-model.trim="name"
                 type="text"
                 class="form-control"
                 placeholder="검색할 이름"
                 required />
        </div>
        <div class="col-auto">
          <button type="submit" class="btn btn-primary" :disabled="loading">
            {{ loading ? '검색중...' : '검색' }}
          </button>
        </div>
      </form>
    </div>

    <!-- 결과 -->
    <div class="flex-grow-1 min-vh-0">
      <MindMapView v-if="root" :root="root.nodeData" class="h-100 w-100" />
      <div v-else-if="error" class="text-danger p-3">{{ error }}</div>
      <div v-else class="h-100 d-flex align-items-center justify-content-center text-muted">
        검색어를 입력하세요.
      </div>
    </div>
  </div>
</template>
