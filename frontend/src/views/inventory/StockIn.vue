<template>
  <div class="stock-in-container">
    <h2>入库管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="耗材名称">
          <el-input v-model="searchForm.name" placeholder="请输入耗材名称"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="primary" @click="handleAdd">新增入库</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="stockInList" style="width: 100%">
        <el-table-column prop="id" label="入库编号" width="120"></el-table-column>
        <el-table-column prop="consumableName" label="耗材名称"></el-table-column>
        <el-table-column prop="quantity" label="入库数量" width="100"></el-table-column>
        <el-table-column prop="supplierName" label="供应商" width="180"></el-table-column>
        <el-table-column prop="inDate" label="入库日期" width="150"></el-table-column>
        <el-table-column prop="operator" label="操作人" width="120"></el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
            <el-button size="small" type="danger">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        class="mt-4"
      ></el-pagination>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

const searchForm = reactive({
  name: ''
})

const stockInList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.name = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

const handleAdd = () => {
  // 打开新增对话框
  console.log('新增入库')
}

// 模拟数据
stockInList.value = [
  {
    id: 'IN001',
    consumableName: '一次性活检钳',
    quantity: 100,
    supplierName: '上海医疗器械有限公司',
    inDate: '2024-01-01',
    operator: '张三'
  },
  {
    id: 'IN002',
    consumableName: '一次性注射针',
    quantity: 200,
    supplierName: '北京医疗用品公司',
    inDate: '2024-01-02',
    operator: '李四'
  }
]

total.value = stockInList.value.length
</script>

<style scoped>
.stock-in-container {
  padding: 20px;
}
</style>