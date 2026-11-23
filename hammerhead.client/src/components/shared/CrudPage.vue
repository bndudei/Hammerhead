<template>
  <div class="card">
    <div class="flex items-center mb-2">
      <h2>{{ pageTitle }}</h2>
      <Button
        v-if="!readOnly"
        label="Add New"
        icon="pi pi-plus"
        severity="success"
        class="ml-auto"
        @click="showItemDialog()"
      />
    </div>

    <DataTable :value="items" dataKey="id" responsiveLayout="scroll">
      <template v-for="col in config" :key="col.field">
        <Column
          v-if="!col.formOnly"
          :field="col.field"
          :header="col.header"
          :sortable="col.sortable"
        >
          <template #body="slotProps">
            <img
              v-if="col.type === 'image' && slotProps.data[col.field]"
              :src="slotProps.data[col.field]"
              :alt="col.altField ? slotProps.data[col.altField] : col.header"
              class="h-16 w-16 rounded object-cover"
              loading="lazy"
            />
            <Tag v-else-if="col.type === 'boolean'" :severity="slotProps.data[col.field] ? 'success' : 'danger'">
              {{ slotProps.data[col.field] ? "Yes" : "No" }}
            </Tag>
            <template v-else-if="col.type !== 'image'">{{ slotProps.data[col.field] }}</template>
          </template>
        </Column>
      </template>

      <Column
        v-if="!readOnly"
        header="Actions"
        :exportable="false"
        style="min-width: 12rem"
      >
        <template #body="slotProps">
          <Button
            icon="pi pi-pencil"
            outlined
            rounded
            class="mr-2"
            @click="showItemDialog(slotProps.data)"
          />
          <Button
            icon="pi pi-trash"
            outlined
            rounded
            severity="danger"
            @click="confirmDeleteItem(slotProps.data)"
          />
        </template>
      </Column>
    </DataTable>

    <Dialog
      v-model:visible="itemDialogVisible"
      :style="{ width: '450px' }"
      :header="dialogTitle"
      :modal="true"
      class="p-fluid"
    >
      <div v-for="col in config" :key="col.field" class="field mb-4">
        <template v-if="!col.readonly && (!col.createOnly || !selectedItem.id)">
          <label :for="col.field" class="font-bold block mb-2">{{ col.header }}</label>

          <InputText
            v-if="col.type === 'text'"
            :id="col.field"
            :model-value="getTextValue(col.field)"
            @update:model-value="setFieldValue(col.field, $event?.trim() ?? '')"
            required
            autofocus
          />
          <InputNumber
            v-else-if="col.type === 'number'"
            :id="col.field"
            :model-value="getNumberValue(col.field)"
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <ToggleSwitch
            v-else-if="col.type === 'boolean'"
            :id="col.field"
            :model-value="getBooleanValue(col.field)"
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <input
            v-else-if="col.type === 'file'"
            :id="col.field"
            type="file"
            :accept="col.accept"
            @change="setFileValue(col.field, $event)"
          />
        </template>
      </div>
      <small v-if="validationError" class="text-red-500">{{ validationError }}</small>

      <template #footer>
        <Button label="Cancel" icon="pi pi-times" text @click="hideItemDialog" />
        <Button label="Save" icon="pi pi-check" @click="saveItem" />
      </template>
    </Dialog>

    <Dialog
      v-model:visible="deleteDialogVisible"
      :style="{ width: '450px' }"
      header="Confirm"
      :modal="true"
    >
      <div class="flex items-center gap-4">
        <i class="pi pi-exclamation-triangle text-3xl text-red-500" />
        <span>Are you sure you want to delete this item?</span>
      </div>
      <template #footer>
        <Button
          label="No"
          icon="pi pi-times"
          text
          @click="deleteDialogVisible = false"
        />
        <Button
          label="Yes"
          icon="pi pi-check"
          severity="danger"
          @click="deleteItem"
        />
      </template>
    </Dialog>
  </div>
</template>

<script setup lang="ts" generic="T extends object">
import { computed, ref } from "vue";
import Button from "primevue/button";
import Column from "primevue/column";
import DataTable from "primevue/datatable";
import Dialog from "primevue/dialog";
import InputNumber from "primevue/inputnumber";
import InputText from "primevue/inputtext";
import Tag from "primevue/tag";
import ToggleSwitch from "primevue/toggleswitch";

interface CrudColumn {
  field: string;
  header: string;
  type?: string;
  sortable?: boolean;
  readonly?: boolean;
  formOnly?: boolean;
  createOnly?: boolean;
  requiredOnCreate?: boolean;
  accept?: string;
  altField?: string;
}

type CrudValue = string | number | boolean | File | number[] | null | undefined;
type CrudRecord = Record<string, CrudValue> & { id?: number | string };

const props = withDefaults(defineProps<{
  pageTitle?: string;
  items: T[];
  config: CrudColumn[];
  readOnly?: boolean;
}>(), {
  pageTitle: "",
  readOnly: true,
});

const emit = defineEmits<{
  save: [item: T];
  delete: [item: T];
}>();

const itemDialogVisible = ref(false);
const deleteDialogVisible = ref(false);
const selectedItem = ref<CrudRecord>({});
const validationError = ref("");

const dialogTitle = computed(() => (selectedItem.value.id ? "Edit Item" : "Add Item"));

const getTextValue = (field: string) => {
  const value = selectedItem.value[field];
  return typeof value === "string" ? value : "";
};

const getNumberValue = (field: string) => {
  const value = selectedItem.value[field];
  return typeof value === "number" ? value : null;
};

const getBooleanValue = (field: string) => selectedItem.value[field] === true;

const setFieldValue = (field: string, value: CrudValue) => {
  selectedItem.value[field] = value;
};

const hideItemDialog = () => {
  itemDialogVisible.value = false;
  validationError.value = "";
};

const showItemDialog = (item?: T) => {
  validationError.value = "";
  if (item) {
    selectedItem.value = Object.assign({}, item) as CrudRecord;
  } else {
    selectedItem.value = props.config.reduce<CrudRecord>((newItem, col) => {
      newItem[col.field] =
        col.type === "boolean" ? false : col.type === "number" ? 0 : col.type === "file" ? null : "";
      return newItem;
    }, {});
  }
  itemDialogVisible.value = true;
};

const setFileValue = (field: string, event: Event) => {
  if (!(event.target instanceof HTMLInputElement)) {
    return;
  }
  selectedItem.value[field] = event.target.files?.[0] ?? null;
  validationError.value = "";
};

const saveItem = () => {
  const missingRequiredFile = props.config.find(
    (col) =>
      col.type === "file" &&
      col.requiredOnCreate &&
      !selectedItem.value.id &&
      !selectedItem.value[col.field],
  );
  if (missingRequiredFile) {
    validationError.value = `${missingRequiredFile.header} is required.`;
    return;
  }

  emit("save", { ...selectedItem.value } as T);
  hideItemDialog();
};

const confirmDeleteItem = (item: T) => {
  selectedItem.value = Object.assign({}, item) as CrudRecord;
  deleteDialogVisible.value = true;
};

const deleteItem = () => {
  emit("delete", { ...selectedItem.value } as T);
  deleteDialogVisible.value = false;
};
</script>
