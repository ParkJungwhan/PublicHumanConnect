<!-- src/components/SearchTab.vue -->
<template>
  <div class="h-100 d-flex flex-column">
    <div class="p-3 border-bottom">
      <form class="row gy-2 gx-2 align-items-center" @submit.prevent="submit">
        <div class="col-auto">
          <label for="name" class="col-form-label">이름</label>
        </div>
        <div class="col-auto">
          <input id="name"
                 v-model.trim="name"
                 type="text"
                 class="form-control"
                 placeholder="검색할 이름 입력"
                 required />
        </div>
        <div class="col-auto">
          <button type="submit" class="btn btn-primary">
            검색
          </button>
        </div>
      </form>
    </div>

    <div class="flex-grow-1 min-vh-0">
      <!-- 결과 mindmap -->
      <MindMapView v-if="root"
                   :root="root"
                   class="h-100 w-100" />
      <div v-else class="h-100 d-flex align-items-center justify-content-center text-muted">
        검색어를 입력해 주세요.
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, watchEffect } from 'vue'
  import MindMapView from './MindMapView.vue'

  const props = defineProps<{ tabId: number }>()
  const emit = defineEmits<{
    (e: 'set-title', payload: { tabId: number; title: string }): void
  }>()

  const name = ref('')
  const root = ref<{ text: string; children?: any[] } | null>(null)

  function submit() {
    // 탭 제목 변경
    emit('set-title', { tabId: props.tabId, title: name.value || '검색' })

    // TODO: 실제 API 연동 대신 샘플 데이터를 만들어 mind map으로 표시
    root.value = buildSampleMind(name.value)
  }

  // 샘플: 입력한 이름을 중심으로 더미 연관 키워드 생성
  function buildSampleMind(n: string) {
    const base = n || 'Unknown'
    return {
      text: base,
      children: [
        { text: 'Profile', children: [{ text: 'Age: ?' }, { text: 'City: ?' }] },
        { text: 'Relations', children: [{ text: 'Friend A' }, { text: 'Team B' }] },
        { text: 'Tags', children: [{ text: 'Developer' }, { text: 'Football' }] },
        { text: 'Notes', children: [{ text: 'Memo 1' }, { text: 'Memo 2' }] }
      ]
    }
  }

  // UX: 폼 포커스
  watchEffect(() => {
    if (!root.value) {
      setTimeout(() => {
        (document.getElementById('name') as HTMLInputElement | null)?.focus()
      }, 0)
    }
  })
</script>
