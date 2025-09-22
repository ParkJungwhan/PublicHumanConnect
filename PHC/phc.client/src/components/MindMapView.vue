<!-- src/components/MindMapView.vue -->
<template>
  <div ref="host" class="mindmap-host"></div>
</template>

<script setup lang="ts">
  import { onMounted, onBeforeUnmount, ref, watch } from 'vue'
  // 타입이 없을 수 있어 any 처리
  // @ts-ignore
  import SimpleMindMap from 'simple-mind-map'
  //import 'simple-mind-map/dist/simple-mind-map.css'

  type MindNode = {
    text: string
    children?: MindNode[]
  }

  // props: 루트 노드와 옵션
  const props = defineProps<{
    root: MindNode
    readonly?: boolean
  }>()

  const host = ref<HTMLDivElement | null>(null)
  let instance: any

  function buildData(root: MindNode) {
    // 라이브러리의 기대 형식: { data: { text, children: [...] } } 혹은 { nodeData: ... }
    // 최신 버전은 nodeData 키를 많이 씀. 둘 다 시도 가능하지만 여기선 nodeData 사용.
    return {
      nodeData: root,
      theme: 'default',
      layout: 'logicalStructure', // 기본(좌우 펼침). 필요 시 'mindMap', 'fishbone' 등으로 교체
      readonly: !!props.readonly,
      // 캔버스 내부 옵션
      view: {
        fit: true,            // 초기 표시에서 화면에 맞추기
        transformOnWheel: true,
      },
    }
  }

  onMounted(() => {
    if (!host.value) return
    instance = new impleMindMap({
      el: host.value,
      data: buildData(props.root),
    })
  })

  onBeforeUnmount(() => {
    try { instance?.destroy?.() } catch { }
  })

  // 데이터가 바뀌면 리렌더
  watch(() => props.root, (val) => {
    if (instance && val) {
      instance.setData(buildData(val))
      instance.render?.()
      // 화면에 맞춤
      instance.view?.fit?.()
    }
  }, { deep: true })
</script>
