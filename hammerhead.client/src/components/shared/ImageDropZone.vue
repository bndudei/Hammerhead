<template>
  <div
    class="image-drop-zone"
    :class="{ 'is-dragging': isDragging }"
    @dragenter.prevent="onDragEnter"
    @dragover.prevent="onDragOver"
    @dragleave.prevent="onDragLeave"
    @drop.prevent="onDrop"
  >
    <input
      ref="fileInput"
      class="sr-only"
      type="file"
      :accept="accept"
      @change="onFileChange"
    />

    <div v-if="modelValue" class="image-drop-preview">
      <img :src="previewUrl" :alt="modelValue.name" class="image-drop-thumbnail" />
      <div class="min-w-0">
        <p class="truncate font-semibold">{{ modelValue.name }}</p>
        <p class="text-sm text-muted">{{ formatBytes(modelValue.size) }}</p>
      </div>
      <Button
        label="Remove"
        icon="pi pi-trash"
        severity="danger"
        text
        @click="removeFile"
      />
    </div>

    <div v-else class="image-drop-prompt">
      <i class="pi pi-image text-[2rem]" aria-hidden="true"></i>
      <p class="font-semibold">Drag an image here, or browse</p>
      <p class="text-sm text-muted">PNG or JPEG, max 5 MiB</p>
      <Button
        label="Browse"
        icon="pi pi-folder-open"
        outlined
        role="button"
        tabindex="0"
        @click="openPicker"
      />
    </div>

    <p v-if="errorMessage" class="image-drop-error" role="alert" aria-live="polite">
      {{ errorMessage }}
    </p>
  </div>
</template>

<script setup lang="ts">
import { onBeforeUnmount, ref, watch } from "vue";
import Button from "primevue/button";

const props = withDefaults(defineProps<{
  modelValue: File | null;
  accept?: string;
  maxBytes?: number;
}>(), {
  accept: "image/png,image/jpeg,.png,.jpg,.jpeg",
  maxBytes: 5 * 1024 * 1024,
});

const emit = defineEmits<{
  "update:modelValue": [file: File | null];
}>();

const fileInput = ref<HTMLInputElement | null>(null);
const previewUrl = ref("");
const errorMessage = ref("");
const isDragging = ref(false);
let dragDepth = 0;

const revokePreview = () => {
  if (previewUrl.value) {
    URL.revokeObjectURL(previewUrl.value);
    previewUrl.value = "";
  }
};

watch(
  () => props.modelValue,
  (file) => {
    revokePreview();
    if (file) {
      previewUrl.value = URL.createObjectURL(file);
    }
  },
  { immediate: true },
);

onBeforeUnmount(revokePreview);

const formatBytes = (bytes: number) => {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KiB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MiB`;
};

const validateFile = (file: File) => {
  if (!["image/png", "image/jpeg"].includes(file.type)) {
    return "Choose a PNG or JPEG image.";
  }
  if (file.size > props.maxBytes) {
    return "The image must be 5 MiB or smaller.";
  }
  return "";
};

const selectFile = (file: File | undefined) => {
  if (!file) return;
  const error = validateFile(file);
  if (error) {
    errorMessage.value = error;
    emit("update:modelValue", null);
    return;
  }
  errorMessage.value = "";
  emit("update:modelValue", file);
};

const openPicker = () => {
  if (!fileInput.value) return;
  fileInput.value.value = "";
  fileInput.value.click();
};

const onFileChange = (event: Event) => {
  if (!(event.target instanceof HTMLInputElement)) return;
  selectFile(event.target.files?.[0]);
};

const onDragEnter = () => {
  dragDepth += 1;
  isDragging.value = true;
};

const onDragOver = () => {
  isDragging.value = true;
};

const onDragLeave = () => {
  dragDepth = Math.max(0, dragDepth - 1);
  if (dragDepth === 0) {
    isDragging.value = false;
  }
};

const onDrop = (event: DragEvent) => {
  dragDepth = 0;
  isDragging.value = false;
  selectFile(event.dataTransfer?.files?.[0]);
};

const removeFile = () => {
  errorMessage.value = "";
  emit("update:modelValue", null);
};
</script>

<style scoped>
.image-drop-zone {
  min-height: 160px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
  padding: 1.25rem;
  border: 2px dashed var(--color-line-strong);
  border-radius: var(--radius-md);
  background: var(--color-surface);
  text-align: center;
}

.image-drop-zone.is-dragging {
  border-color: var(--color-accent);
  background: var(--color-hover);
}

.image-drop-prompt {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
}

.image-drop-preview {
  width: 100%;
  display: grid;
  grid-template-columns: auto minmax(0, 1fr) auto;
  align-items: center;
  gap: 1rem;
  text-align: left;
}

.image-drop-thumbnail {
  width: 96px;
  height: 96px;
  object-fit: cover;
  border-radius: var(--radius-sm);
  border: 1px solid var(--color-line);
}

.image-drop-error {
  color: var(--color-bad);
  font-weight: 600;
}

@media (max-width: 640px) {
  .image-drop-preview {
    grid-template-columns: 1fr;
    justify-items: center;
    text-align: center;
  }
}
</style>
