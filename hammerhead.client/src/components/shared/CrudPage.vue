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
      <Column
        v-for="col in config"
        :key="col.field"
        :field="col.field"
        :header="col.header"
        :sortable="col.sortable"
      >
        <template #body="slotProps" v-if="col.type === 'boolean'">
          <Tag :severity="slotProps.data[col.field] ? 'success' : 'danger'">
            {{ slotProps.data[col.field] ? "Yes" : "No" }}
          </Tag>
        </template>
      </Column>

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
        <template v-if="!col.readonly">
          <label :for="col.field" class="font-bold block mb-2">{{ col.header }}</label>

          <InputText
            v-if="col.type === 'text'"
            :id="col.field"
            v-model.trim="selectedItem[col.field]"
            required
            autofocus
          />
          <InputNumber
            v-else-if="col.type === 'number'"
            :id="col.field"
            v-model="selectedItem[col.field]"
          />
          <ToggleSwitch
            v-else-if="col.type === 'boolean'"
            :id="col.field"
            v-model="selectedItem[col.field]"
          />
        </template>
      </div>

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

<script setup>
import { computed, ref } from "vue";
import Button from "primevue/button";
import Column from "primevue/column";
import DataTable from "primevue/datatable";
import Dialog from "primevue/dialog";
import InputNumber from "primevue/inputnumber";
import InputText from "primevue/inputtext";
import Tag from "primevue/tag";
import ToggleSwitch from "primevue/toggleswitch";

const props = defineProps({
  pageTitle: {
    type: String,
    default: "",
  },
  items: {
    type: Array,
    required: true,
  },
  config: {
    type: Array,
    required: true,
  },
  readOnly: {
    type: Boolean,
    default: true,
  },
});

const emit = defineEmits(["save", "delete"]);

const itemDialogVisible = ref(false);
const deleteDialogVisible = ref(false);
const selectedItem = ref({});

const dialogTitle = computed(() => (selectedItem.value.id ? "Edit Item" : "Add Item"));

const hideItemDialog = () => {
  itemDialogVisible.value = false;
};

const showItemDialog = (item) => {
  if (item) {
    selectedItem.value = { ...item };
  } else {
    selectedItem.value = props.config.reduce((newItem, col) => {
      newItem[col.field] = col.type === "boolean" ? false : col.type === "number" ? 0 : "";
      return newItem;
    }, {});
  }
  itemDialogVisible.value = true;
};

const saveItem = () => {
  emit("save", { ...selectedItem.value });
  hideItemDialog();
};

const confirmDeleteItem = (item) => {
  selectedItem.value = { ...item };
  deleteDialogVisible.value = true;
};

const deleteItem = () => {
  emit("delete", { ...selectedItem.value });
  deleteDialogVisible.value = false;
};
</script>
