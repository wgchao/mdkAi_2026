<template>
  <div class="purchase-execution-container">
    <h2>采购执行管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="采购订单号">
          <el-input v-model="searchForm.orderNo" placeholder="请输入采购订单号"></el-input>
        </el-form-item>
        <el-form-item label="供应商">
          <el-input v-model="searchForm.supplier" placeholder="请输入供应商名称"></el-input>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="searchForm.status" placeholder="请选择状态">
            <el-option label="待下单" value="pending"></el-option>
            <el-option label="已下单" value="ordered"></el-option>
            <el-option label="已到货" value="received"></el-option>
            <el-option label="已完成" value="completed"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="purchaseExecutionList" style="width: 100%">
        <el-table-column prop="id" label="订单编号" width="120"></el-table-column>
        <el-table-column prop="planName" label="关联计划" width="150"></el-table-column>
        <el-table-column prop="supplierName" label="供应商" width="150"></el-table-column>
        <el-table-column prop="totalAmount" label="采购金额" width="120"></el-table-column>
        <el-table-column prop="orderDate" label="下单日期" width="150"></el-table-column>
        <el-table-column prop="expectedDate" label="预计到货日期" width="150"></el-table-column>
        <el-table-column prop="status" label="状态" width="100">
          <template #default="scope">
            <el-tag :type="scope.row.status === 'pending' ? 'info' : scope.row.status === 'ordered' ? 'warning' : scope.row.status === 'received' ? 'success' : 'primary'">
              {{ scope.row.status === 'pending' ? '待下单' : scope.row.status === 'ordered' ? '已下单' : scope.row.status === 'received' ? '已到货' : '已完成' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
            <el-button size="small" type="success" v-if="scope.row.status === 'ordered'">确认到货</el-button>
            <el-button size="small" type="warning" v-if="scope.row.status === 'pending'">下单</el-button>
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
  orderNo: '',
  supplier: '',
  status: ''
})

const purchaseExecutionList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.orderNo = ''
  searchForm.supplier = ''
  searchForm.status = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

// 模拟数据
purchaseExecutionList.value = [
  {
    id: 'PE001',
    planName: '2024年1月采购计划',
    supplierName: '上海医疗器械有限公司',
    totalAmount: 50000,
    orderDate: '2024-01-10',
    expectedDate: '2024-01-20',
    status: 'ordered'
  },
  {
    id: 'PE002',
    planName: '重点耗材紧急采购计划',
    supplierName: '北京医疗用品公司',
    totalAmount: 20000,
    orderDate: '2024-01-15',
    expectedDate: '2024-01-25',
    status: 'received'
  },
  {
    id: 'PE003',
    planName: '2023年12月采购计划',
    supplierName: '广州医疗设备有限公司',
    totalAmount: 80000,
    orderDate: '2023-12-25',
    expectedDate: '2024-01-05',
    status: 'completed'
  }
]

total.value = purchaseExecutionList.value.length
</script>

<style scoped>
.purchase-execution-container {
  padding: 20px;
}
</style>