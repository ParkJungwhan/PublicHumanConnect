<script setup lang="ts">
  import { onMounted, onBeforeUnmount, ref, watch } from 'vue'
  // @ts-ignore
  import SimpleMindMap from 'simple-mind-map'
  //import 'simple-mind-map/dist/simple-mind-map.css'

  const props = defineProps<{ root: any }>()
  const host = ref<HTMLDivElement | null>(null)
  let instance: any

  onMounted(() => {
    if (host.value) {
      instance = new SimpleMindMap({
        el: host.value,
        data: { nodeData: props.root, layout: 'logicalStructure', theme: 'default' }
      })
    }
  })

  watch(() => props.root, (val) => {
    if (instance && val) {
      instance.setData({ nodeData: val })
      instance.render?.()
      instance.view?.fit?.()
    }
  }, { deep: true })

  onBeforeUnmount(() => {
    instance?.destroy?.()
  })
</script>

<template>
  <div ref="host" class="mindmap-host"></div>
</template>
